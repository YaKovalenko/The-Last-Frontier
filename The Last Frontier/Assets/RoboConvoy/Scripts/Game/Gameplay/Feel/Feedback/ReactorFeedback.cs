using System;
using Zenject;

namespace RoboConvoy
{
    public class ReactorFeedback : IInitializable, IDisposable
    {
        private const float HitDuration = 0.6f;
        private const float Forever = -1f;

        private readonly GameSession _session;
        private readonly ReactorRepair _repair;
        private readonly FeelSettings _settings;
        private readonly HapticsService _haptics;
        private readonly FloatingNumbers _numbers;
        private readonly FlipbookPlayer _flipbooks;
        private readonly ReactorHitAnimation _hit;
        private readonly ConvoyPositions _positions;

        public ReactorFeedback(GameSession session, ReactorRepair repair, FeelSettings settings, HapticsService haptics,
            FloatingNumbers numbers, FlipbookPlayer flipbooks, ReactorHitAnimation hit, ConvoyPositions positions)
        {
            _session = session;
            _repair = repair;
            _settings = settings;
            _haptics = haptics;
            _numbers = numbers;
            _flipbooks = flipbooks;
            _hit = hit;
            _positions = positions;
        }

        public void Initialize()
        {
            _session.ModuleEscaped += OnEscaped;
            _session.Finished += OnFinished;
            _repair.Repaired += OnRepaired;
        }

        public void Dispose()
        {
            _session.ModuleEscaped -= OnEscaped;
            _session.Finished -= OnFinished;
            _repair.Repaired -= OnRepaired;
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
            if (defeat) _hit.Play(Forever);
        }

        private void OnRepaired(int amount)
        {
            _numbers.Show(_positions.Reactor(0.6f), $"+{amount}", FeelColors.Repair, 1.5f);
            if (_settings.ShieldCap == null) return;
            _flipbooks.Play("Shield", new[] { _settings.ShieldCap }, _positions.Reactor(0.75f), 2.6f, 1.1f,
                UnityEngine.Vector2.zero, 20);
        }
    }
}
