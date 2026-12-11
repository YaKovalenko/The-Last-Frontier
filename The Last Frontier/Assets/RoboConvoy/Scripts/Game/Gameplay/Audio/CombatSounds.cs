using System;
using Zenject;

namespace RoboConvoy
{
    public class CombatSounds : IInitializable, IDisposable
    {
        private readonly AudioService _audio;
        private readonly GameSession _session;
        private readonly DamageResolver _damage;
        private readonly TurretController _turret;

        public CombatSounds(AudioService audio, GameSession session, DamageResolver damage, TurretController turret)
        {
            _audio = audio;
            _session = session;
            _damage = damage;
            _turret = turret;
        }

        public void Initialize()
        {
            _turret.Fired += OnFired;
            _damage.ModuleDamaged += OnDamaged;
            _damage.ModuleDestroyed += OnDestroyed;
            _damage.ChainReaction += OnChain;
            _session.ModuleEscaped += OnEscaped;
            _session.WaveStarted += OnWave;
        }

        public void Dispose()
        {
            _turret.Fired -= OnFired;
            _damage.ModuleDamaged -= OnDamaged;
            _damage.ModuleDestroyed -= OnDestroyed;
            _damage.ChainReaction -= OnChain;
            _session.ModuleEscaped -= OnEscaped;
            _session.WaveStarted -= OnWave;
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

        private void OnEscaped(ConvoyModule m) => _audio.Play("sfx_reactor_breach", 0.6f, 0f, 0.3f);

        private void OnWave(int wave)
        {
            if (wave > 0) _audio.Play("sfx_banner", 0.6f);
        }
    }
}
