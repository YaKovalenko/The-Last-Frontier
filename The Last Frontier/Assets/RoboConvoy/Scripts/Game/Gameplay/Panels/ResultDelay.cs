using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class ResultDelay : IInitializable, ITickable, IDisposable
    {
        private const float DefeatDelay = 1.8f;
        private const float VictoryDelay = 0.9f;

        private readonly GameSession _session;
        private GameResult _result;
        private float _left = -1f;

        public ResultDelay(GameSession session) => _session = session;

        public event Action<GameResult> Elapsed;

        public void Initialize() => _session.Finished += OnFinished;

        public void Dispose() => _session.Finished -= OnFinished;

        public void Tick()
        {
            if (_left < 0f) return;
            _left -= Time.unscaledDeltaTime;
            if (_left < 0f) Elapsed?.Invoke(_result);
        }

        private void OnFinished(GameResult result)
        {
            _result = result;
            _left = result.Outcome == Outcome.Defeat ? DefeatDelay : VictoryDelay;
        }
    }
}
