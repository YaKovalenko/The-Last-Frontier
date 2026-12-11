using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class HitStop : ITickable, IDisposable
    {
        private const float SlowScale = 0.05f;

        private readonly FeelSettings _settings;
        private readonly GameSession _session;
        private float _left;

        public HitStop(FeelSettings settings, GameSession session)
        {
            _settings = settings;
            _session = session;
        }

        public void Trigger()
        {
            if (_session.State != GameState.Playing) return;
            _left = _settings.HitStop;
            Time.timeScale = SlowScale;
        }

        public void Tick()
        {
            if (_left <= 0f) return;
            _left -= Time.unscaledDeltaTime;
            if (_left <= 0f) Restore();
        }

        public void Dispose()
        {
            if (_left > 0f) Restore();
        }

        private static void Restore()
        {
            if (Time.timeScale > 0f) Time.timeScale = 1f;
        }
    }
}
