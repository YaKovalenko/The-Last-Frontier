using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    /// <summary>
    /// Match state, waves, progress and outcome. Outcome is decided once per simulation tick in ResolveTick().
    /// Without a Reactor (classic rules) any alive module reaching the end loses the match.
    /// With a Reactor every arriving module damages it and leaves the field; the match is lost when its HP hits 0.
    /// A cleared wave starts the next one (same convoy revived, tougher) after WavePlan.Gap; the last one wins.
    /// </summary>
    public sealed class GameSession : IDisposable
    {
        private readonly Convoy _convoy;
        private readonly DamageResolver _damage;
        private readonly Reactor _reactor;
        private readonly WavePlan _waves;
        private readonly ConvoyMotion _motion;
        private readonly int[] _baseHp;
        private readonly List<int> _reachedThisTick = new List<int>(8);
        private int _killedBefore;
        private float _gapLeft = -1f;

        public GameState State { get; private set; } = GameState.Loading;
        public float ElapsedSeconds { get; private set; }
        public bool IsFinished => State == GameState.Victory || State == GameState.Defeat;
        public GameResult? Result { get; private set; }
        public int WaveIndex { get; private set; }
        public int WaveCount => _waves?.Count ?? 1;
        public bool BetweenWaves => _gapLeft >= 0f;
        /// <summary>Kills over all waves.</summary>
        public int Destroyed => _killedBefore + _convoy.KilledCount;
        /// <summary>Modules over all waves.</summary>
        public int Total => _convoy.Total * WaveCount;
        public Reactor Reactor => _reactor;

        public event Action<GameState> StateChanged;
        /// <summary>Current wave: (killed, modules in the wave).</summary>
        public event Action<int, int> ProgressChanged;
        public event Action<GameResult> Finished;
        /// <summary>Module reached the reactor and left the field (reactor rules only).</summary>
        public event Action<ConvoyModule> ModuleEscaped;
        public event Action<int> WaveCleared;
        public event Action<int> WaveStarted;

        public GameSession(Convoy convoy, DamageResolver damage, Reactor reactor = null, WavePlan waves = null, ConvoyMotion motion = null)
        {
            _convoy = convoy;
            _damage = damage;
            _reactor = reactor;
            _waves = waves;
            _motion = motion;
            _baseHp = new int[convoy.Total];
            for (var i = 0; i < convoy.Total; i++) _baseHp[i] = convoy[i].MaxHp;
            _damage.ModuleDestroyed += OnModuleDestroyed;
        }

        public void Dispose() => _damage.ModuleDestroyed -= OnModuleDestroyed;

        public void Begin()
        {
            if (State != GameState.Loading) return;
            SetState(GameState.Playing);
            WaveStarted?.Invoke(0);
            ProgressChanged?.Invoke(_convoy.KilledCount, _convoy.Total);
        }

        public void Pause() { if (State == GameState.Playing) SetState(GameState.Paused); }
        public void Resume() { if (State == GameState.Paused) SetState(GameState.Playing); }

        public void AdvanceTime(float dt)
        {
            if (State != GameState.Playing) return;
            ElapsedSeconds += dt;
            if (_gapLeft < 0f) return;
            _gapLeft -= dt;
            if (_gapLeft < 0f) StartNextWave();
        }

        public void ReportReachedReactor(int index)
        {
            if (State == GameState.Playing && !_reachedThisTick.Contains(index)) _reachedThisTick.Add(index);
        }

        /// <summary>Call once at the end of every simulation tick, after movement and damage.</summary>
        public void ResolveTick()
        {
            if (State != GameState.Playing) { _reachedThisTick.Clear(); return; }

            var breached = false;
            foreach (var i in _reachedThisTick)
            {
                if (!_convoy[i].IsAlive) continue;
                if (_reactor == null) { breached = true; break; }
                var module = _convoy[i];
                _convoy.Escape(i);
                _reactor.Damage(_waves?.ReactorDamagePerModule ?? _reactor.MaxHp);
                ModuleEscaped?.Invoke(module);
            }
            _reachedThisTick.Clear();

            if (breached || (_reactor != null && _reactor.IsDestroyed)) { TryFinish(Outcome.Defeat); return; }
            if (_convoy.AliveCount > 0 || BetweenWaves) return;

            if (WaveIndex + 1 < WaveCount)
            {
                WaveCleared?.Invoke(WaveIndex);
                _gapLeft = _waves.Gap;
                if (_gapLeft <= 0f) StartNextWave();
            }
            else TryFinish(Outcome.Victory);
        }

        private void StartNextWave()
        {
            _gapLeft = -1f;
            _killedBefore += _convoy.KilledCount;
            WaveIndex++;
            var mul = _waves.HpMultiplier(WaveIndex);
            _convoy.Revive(kind =>
            {
                for (var i = 0; i < _convoy.Total; i++)
                    if (_convoy[i].Kind == kind) return Math.Max(1, (int)Math.Round(_baseHp[i] * mul));
                return 1;
            });
            _motion?.Restart(_waves.SpeedMultiplier(WaveIndex));
            WaveStarted?.Invoke(WaveIndex);
            ProgressChanged?.Invoke(0, _convoy.Total);
        }

        private bool TryFinish(Outcome outcome)
        {
            if (IsFinished) return false;
            var result = new GameResult(outcome, Destroyed, Total, ElapsedSeconds);
            Result = result;
            SetState(outcome == Outcome.Victory ? GameState.Victory : GameState.Defeat);
            Finished?.Invoke(result);
            return true;
        }

        private void OnModuleDestroyed(ConvoyModule _, DamageCause __) => ProgressChanged?.Invoke(_convoy.KilledCount, _convoy.Total);

        private void SetState(GameState state)
        {
            if (State == state) return;
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
