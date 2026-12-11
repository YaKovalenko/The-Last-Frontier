using System;
using Zenject;

namespace RoboConvoy
{
    public class ReactorFeedback : IInitializable, IDisposable
    {
        private const float HitDuration = 0.6f;

        private readonly GameSession _session;
        private readonly FeelSettings _settings;
        private readonly HapticsService _haptics;
        private readonly FloatingNumbers _numbers;
        private readonly ReactorHitAnimation _hit;
        private readonly ConvoyPositions _positions;
        private readonly ReactorDestruction _destruction;

        public ReactorFeedback(GameSession session, FeelSettings settings, HapticsService haptics,
            FloatingNumbers numbers, ReactorHitAnimation hit, ConvoyPositions positions, ReactorDestruction destruction)
        {
            _session = session;
            _settings = settings;
            _haptics = haptics;
            _numbers = numbers;
            _hit = hit;
            _positions = positions;
            _destruction = destruction;
        }

        public void Initialize()
        {
            _session.ModuleEscaped += OnEscaped;
            _session.Finished += OnFinished;
        }

        public void Dispose()
        {
            _session.ModuleEscaped -= OnEscaped;
            _session.Finished -= OnFinished;
        }

        private void OnEscaped(ConvoyModule module)
        {
            _settings.Shake?.Add(_settings.ChainShake);
            _haptics?.Play(HapticKind.Heavy);
            _numbers.Show(_positions.Reactor(0.6f), "REACTOR HIT!", FeelColors.ReactorDamage, 1.4f);
            _hit.Play(HitDuration);
        }

        private void OnFinished(GameResult result)
        {
            var defeat = result.Outcome == Outcome.Defeat;
            _haptics?.Play(defeat ? HapticKind.Heavy : HapticKind.Success);
            if (defeat) _destruction.Play();
        }
    }
}
