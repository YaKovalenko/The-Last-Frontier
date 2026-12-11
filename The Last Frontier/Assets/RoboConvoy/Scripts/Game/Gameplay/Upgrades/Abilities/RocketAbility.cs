using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    public class RocketAbility : IAbility, IDisposable
    {
        private const float ArmDelay = 0.5f;

        private readonly UpgradeLevels _levels;
        private readonly DamageResolver _damage;
        private readonly GameSession _session;
        private readonly AbilityTargets _targets;
        private readonly List<(int index, float left)> _inFlight = new List<(int, float)>();
        private float _timer;

        public RocketAbility(UpgradeLevels levels, DamageResolver damage, GameSession session, AbilityTargets targets)
        {
            _levels = levels;
            _damage = damage;
            _session = session;
            _targets = targets;
            _levels.Raised += OnRaised;
        }

        public event Action<int> Launched;
        public event Action<int> Hit;

        public float FlightTime => 0.35f;

        private int Level => _levels[UpgradeKind.Rocket];
        private float Interval => Level switch { 1 => 6f, 2 => 4.5f, _ => 3.5f };
        private int Damage => 50 + 30 * Level;

        public void Dispose() => _levels.Raised -= OnRaised;

        public void Tick(float dt)
        {
            Fly(dt);
            if (_session.BetweenWaves || Level == 0) return;
            if ((_timer -= dt) <= 0f) Launch();
        }

        private void OnRaised(UpgradeKind kind)
        {
            if (kind == UpgradeKind.Rocket) _timer = ArmDelay;
        }

        private void Launch()
        {
            var target = _targets.Front(1);
            if (target.Count == 0) return;
            _timer = Interval;
            _inFlight.Add((target[0], FlightTime));
            Launched?.Invoke(target[0]);
        }

        private void Fly(float dt)
        {
            for (var i = _inFlight.Count - 1; i >= 0; i--)
            {
                var (index, left) = _inFlight[i];
                left -= dt;
                if (left > 0f) { _inFlight[i] = (index, left); continue; }
                _inFlight.RemoveAt(i);
                Impact(index);
            }
        }

        private void Impact(int index)
        {
            if (_damage.ApplyHit(index, Damage))
            {
                _damage.ApplyHit(index - 1, Damage / 2);
                _damage.ApplyHit(index + 1, Damage / 2);
            }
            Hit?.Invoke(index);
        }
    }
}
