using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public enum UpgradeKind { Cannon, Rocket, Tesla, Repair }

    /// <summary>
    /// In-match economy and turret upgrades bought with coins:
    /// Cannon (more damage per shot), Rocket (periodic missile with splash), Tesla (periodic chain zap),
    /// Repair (restores reactor HP; can be bought again). Ticked by GameplayCoordinator only while playing.
    /// </summary>
    public sealed class UpgradeService : IDisposable
    {
        public const int CannonMax = 5, RocketMax = 3, TeslaMax = 3;
        private const float RocketFlight = 0.35f;

        private readonly Wallet _wallet;
        private readonly Reactor _reactor;
        private readonly Convoy _convoy;
        private readonly ConvoyMotion _motion;
        private readonly DamageResolver _damage;
        private readonly GameSession _session;
        private readonly LevelConfig _config;
        private readonly Dictionary<UpgradeKind, int> _levels = new Dictionary<UpgradeKind, int>
        {
            { UpgradeKind.Cannon, 1 }, { UpgradeKind.Rocket, 0 }, { UpgradeKind.Tesla, 0 }, { UpgradeKind.Repair, 0 },
        };
        private readonly List<(int index, float left)> _rocketsInFlight = new List<(int, float)>();
        private float _rocketTimer, _teslaTimer;

        public event Action Changed;
        /// <summary>Rocket launched at module index (fx flies it for <see cref="RocketFlightTime"/>).</summary>
        public event Action<int> RocketLaunched;
        public event Action<int> RocketHit;
        /// <summary>Tesla zapped these module indices, in chain order.</summary>
        public event Action<IReadOnlyList<int>> TeslaZapped;
        public event Action<int> Repaired;

        public float RocketFlightTime => RocketFlight;

        public UpgradeService(Wallet wallet, Reactor reactor, Convoy convoy, ConvoyMotion motion, DamageResolver damage,
            GameSession session, LevelConfig config)
        {
            _wallet = wallet;
            _reactor = reactor;
            _convoy = convoy;
            _motion = motion;
            _damage = damage;
            _session = session;
            _config = config;
            _damage.ModuleDestroyed += OnDestroyed;
            _session.WaveCleared += OnWaveCleared;
            _wallet.Changed += OnWalletChanged;
            _reactor.Changed += OnReactorChanged;
        }

        public void Dispose()
        {
            _damage.ModuleDestroyed -= OnDestroyed;
            _session.WaveCleared -= OnWaveCleared;
            _wallet.Changed -= OnWalletChanged;
            _reactor.Changed -= OnReactorChanged;
        }

        public int Level(UpgradeKind kind) => _levels[kind];

        public bool IsMaxed(UpgradeKind kind) => kind switch
        {
            UpgradeKind.Cannon => _levels[kind] >= CannonMax,
            UpgradeKind.Rocket => _levels[kind] >= RocketMax,
            UpgradeKind.Tesla => _levels[kind] >= TeslaMax,
            _ => _reactor.Hp >= _reactor.MaxHp,
        };

        public int Cost(UpgradeKind kind) => kind switch
        {
            UpgradeKind.Cannon => 120 + 60 * (_levels[kind] - 1),
            UpgradeKind.Rocket => 120 + 80 * _levels[kind],
            UpgradeKind.Tesla => 160 + 80 * _levels[kind],
            _ => 100 + 50 * _levels[kind],
        };

        public bool CanBuy(UpgradeKind kind) => !IsMaxed(kind) && _wallet.Coins >= Cost(kind) && !_session.IsFinished;

        public bool TryBuy(UpgradeKind kind)
        {
            if (!CanBuy(kind) || !_wallet.TrySpend(Cost(kind))) return false;
            _levels[kind]++;
            if (kind == UpgradeKind.Repair)
            {
                var amount = Mathf.RoundToInt(_reactor.MaxHp * 0.3f);
                _reactor.Repair(amount);
                Repaired?.Invoke(amount);
            }
            if (kind == UpgradeKind.Rocket) _rocketTimer = 0.5f;
            if (kind == UpgradeKind.Tesla) _teslaTimer = 0.5f;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Damage of one cannon shot with the Cannon upgrade applied.</summary>
        public int CannonDamage(int baseDamage) => Mathf.RoundToInt(baseDamage * (1f + 0.3f * (_levels[UpgradeKind.Cannon] - 1)));

        public float RocketInterval => _levels[UpgradeKind.Rocket] switch { 1 => 6f, 2 => 4.5f, _ => 3.5f };
        public int RocketDamage => 50 + 30 * _levels[UpgradeKind.Rocket];
        public float TeslaInterval => 3f;
        public int TeslaDamage => 15 + 12 * _levels[UpgradeKind.Tesla];
        public int TeslaTargets => 1 + _levels[UpgradeKind.Tesla];

        public void Tick(float dt)
        {
            for (var i = _rocketsInFlight.Count - 1; i >= 0; i--)
            {
                var (index, left) = _rocketsInFlight[i];
                left -= dt;
                if (left > 0f) { _rocketsInFlight[i] = (index, left); continue; }
                _rocketsInFlight.RemoveAt(i);
                if (_damage.ApplyHit(index, RocketDamage))
                {
                    _damage.ApplyHit(index - 1, RocketDamage / 2);
                    _damage.ApplyHit(index + 1, RocketDamage / 2);
                }
                RocketHit?.Invoke(index);
            }

            if (_session.BetweenWaves) return;

            if (_levels[UpgradeKind.Rocket] > 0 && (_rocketTimer -= dt) <= 0f)
            {
                var target = FrontTargets(1);
                if (target.Count > 0)
                {
                    _rocketTimer = RocketInterval;
                    _rocketsInFlight.Add((target[0], RocketFlight));
                    RocketLaunched?.Invoke(target[0]);
                }
            }

            if (_levels[UpgradeKind.Tesla] > 0 && (_teslaTimer -= dt) <= 0f)
            {
                var targets = FrontTargets(TeslaTargets);
                if (targets.Count > 0)
                {
                    _teslaTimer = TeslaInterval;
                    TeslaZapped?.Invoke(targets);
                    foreach (var i in targets) _damage.ApplyHit(i, TeslaDamage);
                }
            }
        }

        /// <summary>Alive, on-screen modules closest to the reactor first.</summary>
        private List<int> FrontTargets(int count)
        {
            var list = new List<int>(count);
            for (var i = 0; i < _convoy.Total && list.Count < count; i++)
                if (_convoy[i].IsAlive && !_motion.IsBeforeEntry(i)) list.Add(i);
            return list;
        }

        private void OnDestroyed(ConvoyModule m, DamageCause _) =>
            _wallet.Add(m.Kind == ModuleKind.WeakPoint ? _config.CoinsPerWeakPoint : _config.CoinsPerKill);

        private void OnWaveCleared(int _) => _wallet.Add(_config.CoinsPerWave);
        private void OnWalletChanged(int _, int __) => Changed?.Invoke();
        private void OnReactorChanged(int _, int __, int ___) => Changed?.Invoke();
    }
}
