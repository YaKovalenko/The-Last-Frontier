using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    public class GameSession : IDisposable
    {
        private readonly Convoy _convoy;
        private readonly DamageResolver _damage;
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
        public int Destroyed => _killedBefore + _convoy.KilledCount;
        public int Total => _convoy.Total * WaveCount;

        public event Action<GameState> StateChanged;
        public event Action<int, int> ProgressChanged;
        public event Action<GameResult> Finished;
        public event Action<ConvoyModule> ModuleEscaped;
        public event Action<int> WaveCleared;
        public event Action<int> WaveStarted;

        public GameSession(Convoy convoy, DamageResolver damage, WavePlan waves = null, ConvoyMotion motion = null)
        {
            _convoy = convoy;
            _damage = damage;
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

        public void ResolveTick()
        {
            var breached = State == GameState.Playing && ResolveEscapes();
            _reachedThisTick.Clear();
            if (State != GameState.Playing) return;
            if (breached) { TryFinish(Outcome.Defeat); return; }
            if (_convoy.AliveCount == 0 && !BetweenWaves) CompleteWave();
        }

        private bool ResolveEscapes()
        {
            var breached = false;
            foreach (var i in _reachedThisTick)
            {
                if (!_convoy[i].IsAlive) continue;
                Escape(i);
                breached = true;
            }
            return breached;
        }

        private void Escape(int index)
        {
            var module = _convoy[index];
            _convoy.Escape(index);
            ModuleEscaped?.Invoke(module);
        }

        private void CompleteWave()
        {
            if (WaveIndex + 1 >= WaveCount) { TryFinish(Outcome.Victory); return; }
            WaveCleared?.Invoke(WaveIndex);
            _gapLeft = _waves.Gap;
            if (_gapLeft <= 0f) StartNextWave();
        }

        private void StartNextWave()
        {
            _gapLeft = -1f;
            _killedBefore += _convoy.KilledCount;
            WaveIndex++;
            var mul = _waves.HpMultiplier(WaveIndex);
            _convoy.Revive(kind => ScaledHp(kind, mul));
            _motion?.Restart(_waves.SpeedMultiplier(WaveIndex));
            WaveStarted?.Invoke(WaveIndex);
            ProgressChanged?.Invoke(0, _convoy.Total);
        }

        private int ScaledHp(ModuleKind kind, float multiplier)
        {
            for (var i = 0; i < _convoy.Total; i++)
                if (_convoy[i].Kind == kind) return Math.Max(1, (int)Math.Round(_baseHp[i] * multiplier));
            return 1;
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
