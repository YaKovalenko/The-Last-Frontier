using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    /// <summary>
    /// Match state, progress and outcome. Outcome is decided once per simulation tick in ResolveTick():
    /// any module that reached the reactor and is still alive after damage => Defeat; else zero alive => Victory.
    /// </summary>
    public sealed class GameSession : IDisposable
    {
        private readonly Convoy _convoy;
        private readonly DamageResolver _damage;
        private readonly List<int> _reachedThisTick = new List<int>(8);

        public GameState State { get; private set; } = GameState.Loading;
        public float ElapsedSeconds { get; private set; }
        public bool IsFinished => State == GameState.Victory || State == GameState.Defeat;
        public GameResult? Result { get; private set; }
        public int Destroyed => _convoy.DestroyedCount;
        public int Total => _convoy.Total;

        public event Action<GameState> StateChanged;
        public event Action<int, int> ProgressChanged;
        public event Action<GameResult> Finished;

        public GameSession(Convoy convoy, DamageResolver damage)
        {
            _convoy = convoy;
            _damage = damage;
            _damage.ModuleDestroyed += OnModuleDestroyed;
        }

        public void Dispose() => _damage.ModuleDestroyed -= OnModuleDestroyed;

        public void Begin()
        {
            if (State != GameState.Loading) return;
            SetState(GameState.Playing);
            ProgressChanged?.Invoke(Destroyed, Total);
        }

        public void Pause() { if (State == GameState.Playing) SetState(GameState.Paused); }
        public void Resume() { if (State == GameState.Paused) SetState(GameState.Playing); }

        public void AdvanceTime(float dt)
        {
            if (State == GameState.Playing) ElapsedSeconds += dt;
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
                if (_convoy[i].IsAlive) { breached = true; break; }
            _reachedThisTick.Clear();

            if (breached) TryFinish(Outcome.Defeat);
            else if (_convoy.AliveCount == 0) TryFinish(Outcome.Victory);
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

        private void OnModuleDestroyed(ConvoyModule _, DamageCause __) => ProgressChanged?.Invoke(Destroyed, Total);

        private void SetState(GameState state)
        {
            if (State == state) return;
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
