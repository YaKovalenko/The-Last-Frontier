using System;
using System.Collections.Generic;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Maps gameplay events to sounds (AudioService is app-wide; this lives with the gameplay scene).</summary>
    public sealed class GameAudio : IInitializable, IDisposable
    {
        private readonly AudioService _audio;
        private readonly GameSession _session;
        private readonly DamageResolver _damage;
        private readonly TurretController _turret;
        private readonly UpgradeService _upgrades;

        public GameAudio(AudioService audio, GameSession session, DamageResolver damage, TurretController turret,
            [InjectOptional] UpgradeService upgrades)
        {
            _audio = audio;
            _session = session;
            _damage = damage;
            _turret = turret;
            _upgrades = upgrades;
        }

        public void Initialize()
        {
            _audio.PlayMusic("music_battle", 0.4f);
            _audio.Loop("sfx_convoy_loop", true, 0.18f);
            _audio.Loop("sfx_reactor_hum", true, 0.12f);
            _turret.Fired += OnFired;
            _damage.ModuleDamaged += OnDamaged;
            _damage.ModuleDestroyed += OnDestroyed;
            _damage.ChainReaction += OnChain;
            _session.ModuleEscaped += OnEscaped;
            _session.WaveStarted += OnWave;
            _session.Finished += OnFinished;
            if (_upgrades != null)
            {
                _upgrades.Changed += OnUpgrade;
                _upgrades.RocketLaunched += OnRocket;
                _upgrades.RocketHit += OnRocketHit;
                _upgrades.TeslaZapped += OnTesla;
                _upgrades.Repaired += OnRepaired;
            }
        }

        public void Dispose()
        {
            _audio.StopAllLoops();
            _turret.Fired -= OnFired;
            _damage.ModuleDamaged -= OnDamaged;
            _damage.ModuleDestroyed -= OnDestroyed;
            _damage.ChainReaction -= OnChain;
            _session.ModuleEscaped -= OnEscaped;
            _session.WaveStarted -= OnWave;
            _session.Finished -= OnFinished;
            if (_upgrades != null)
            {
                _upgrades.Changed -= OnUpgrade;
                _upgrades.RocketLaunched -= OnRocket;
                _upgrades.RocketHit -= OnRocketHit;
                _upgrades.TeslaZapped -= OnTesla;
                _upgrades.Repaired -= OnRepaired;
            }
        }

        private void OnFired() => _audio.Play("sfx_shot", 0.35f, 0.08f, 0.07f);

        private void OnDamaged(ConvoyModule m, int amount, DamageCause cause) =>
            _audio.Play(m.Kind == ModuleKind.WeakPoint ? "sfx_hit_armor" : "sfx_hit_metal", 0.3f, 0.1f, 0.09f);

        private void OnDestroyed(ConvoyModule m, DamageCause cause)
        {
            if (m.Kind == ModuleKind.WeakPoint) _audio.Play("sfx_weak_explode", 0.9f, 0f, 0.2f);
            else _audio.Play("sfx_module_explode", 0.7f, 0.08f, 0.06f);
        }

        private void OnChain(ConvoyModule source, int hits) => _audio.Play("sfx_chain", 0.7f);
        private void OnEscaped(ConvoyModule m) => _audio.Play("sfx_reactor_breach", 0.9f, 0f, 0.3f);
        private void OnWave(int wave) { if (wave > 0) _audio.Play("sfx_banner", 0.6f); }
        private int _lastLevels = -1;

        private void OnUpgrade()
        {
            var sum = 0;
            foreach (UpgradeKind k in Enum.GetValues(typeof(UpgradeKind))) sum += _upgrades.Level(k);
            if (_lastLevels >= 0 && sum > _lastLevels) _audio.Play("ftue_step_done", 0.7f, 0f);
            _lastLevels = sum;
        }

        private void OnRocket(int target) => _audio.Play("sfx_banner", 0.35f, 0.1f);
        private void OnRocketHit(int target) => _audio.Play("sfx_module_explode", 0.6f, 0.1f);
        private void OnTesla(IReadOnlyList<int> targets) => _audio.Play("sfx_chain", 0.45f, 0.1f);
        private void OnRepaired(int amount) => _audio.Play("ui_row_reveal", 0.8f, 0f);

        private void OnFinished(GameResult result)
        {
            _audio.StopAllLoops();
            _audio.StopMusic(0.3f);
            _audio.Play(result.Outcome == Outcome.Defeat ? "stinger_defeat" : "stinger_victory", 1f, 0f);
        }
    }
}
