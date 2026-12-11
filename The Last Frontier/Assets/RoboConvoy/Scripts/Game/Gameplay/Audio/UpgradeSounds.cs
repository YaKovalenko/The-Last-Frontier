using System;
using System.Collections.Generic;
using Zenject;

namespace RoboConvoy
{
    public class UpgradeSounds : IInitializable, IDisposable
    {
        private readonly AudioService _audio;
        private readonly UpgradeLevels _levels;
        private readonly RocketAbility _rockets;
        private readonly TeslaAbility _tesla;
        private readonly ReactorRepair _repair;

        public UpgradeSounds(AudioService audio, UpgradeLevels levels, RocketAbility rockets, TeslaAbility tesla, ReactorRepair repair)
        {
            _audio = audio;
            _levels = levels;
            _rockets = rockets;
            _tesla = tesla;
            _repair = repair;
        }

        public void Initialize()
        {
            _levels.Raised += OnRaised;
            _rockets.Launched += OnRocket;
            _rockets.Hit += OnRocketHit;
            _tesla.Zapped += OnTesla;
            _repair.Repaired += OnRepaired;
        }

        public void Dispose()
        {
            _levels.Raised -= OnRaised;
            _rockets.Launched -= OnRocket;
            _rockets.Hit -= OnRocketHit;
            _tesla.Zapped -= OnTesla;
            _repair.Repaired -= OnRepaired;
        }

        private void OnRaised(UpgradeKind kind) => _audio.Play("ftue_step_done", 0.7f, 0f);

        private void OnRocket(int target) => _audio.Play("sfx_banner", 0.35f, 0.1f);

        private void OnRocketHit(int target) => _audio.Play("sfx_module_explode", 0.6f, 0.1f);

        private void OnTesla(IReadOnlyList<int> targets) => _audio.Play("sfx_chain", 0.45f, 0.1f);

        private void OnRepaired(int amount) => _audio.Play("ui_row_reveal", 0.8f, 0f);
    }
}
