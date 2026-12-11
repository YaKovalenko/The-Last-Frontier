using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Reusable gameplay feedback: hit sparks, explosions, weak point pulse, muzzle flash. All pooled.</summary>
    public sealed class VfxService : IInitializable, ITickable, IDisposable
    {
        public const string HitId = "VfxHit";
        public const string ExplosionId = "VfxExplosion";
        public const string MuzzleId = "VfxMuzzle";

        private readonly VfxBurst.Pool _hit;
        private readonly VfxBurst.Pool _explosion;
        private readonly VfxBurst.Pool _muzzle;
        private readonly VfxPulse.Pool _pulse;
        private readonly DamageResolver _damage;
        private readonly ConvoyController _convoy;
        private readonly TurretController _turret;
        private readonly TurretView _turretView;
        private readonly LevelDefinition _level;
        private readonly HapticsService _haptics;

        private readonly List<(VfxBurst item, VfxBurst.Pool pool)> _bursts = new List<(VfxBurst, VfxBurst.Pool)>(32);
        private readonly List<VfxPulse> _pulses = new List<VfxPulse>(2);

        public VfxService(
            [Inject(Id = HitId)] VfxBurst.Pool hit,
            [Inject(Id = ExplosionId)] VfxBurst.Pool explosion,
            [Inject(Id = MuzzleId)] VfxBurst.Pool muzzle,
            VfxPulse.Pool pulse, DamageResolver damage, ConvoyController convoy,
            TurretController turret, TurretView turretView, LevelDefinition level, HapticsService haptics)
        {
            _hit = hit;
            _explosion = explosion;
            _muzzle = muzzle;
            _pulse = pulse;
            _damage = damage;
            _convoy = convoy;
            _turret = turret;
            _turretView = turretView;
            _level = level;
            _haptics = haptics;
        }

        public void Initialize()
        {
            _damage.ModuleDamaged += OnDamaged;
            _damage.ModuleDestroyed += OnDestroyed;
            _damage.ChainReaction += OnChain;
            _turret.Fired += OnFired;
        }

        public void Dispose()
        {
            _damage.ModuleDamaged -= OnDamaged;
            _damage.ModuleDestroyed -= OnDestroyed;
            _damage.ChainReaction -= OnChain;
            _turret.Fired -= OnFired;
        }

        public void Tick()
        {
            for (var i = _bursts.Count - 1; i >= 0; i--)
            {
                if (!_bursts[i].item.IsDone) continue;
                _bursts[i].pool.Despawn(_bursts[i].item);
                _bursts.RemoveAt(i);
            }
            for (var i = _pulses.Count - 1; i >= 0; i--)
            {
                if (!_pulses[i].IsDone) continue;
                _pulse.Despawn(_pulses[i]);
                _pulses.RemoveAt(i);
            }
        }

        private Vector2 PositionOf(int index) => _convoy.Views[index].Position;

        private VfxBurst Burst(VfxBurst.Pool pool, Vector2 at)
        {
            var item = pool.Spawn(at);
            _bursts.Add((item, pool));
            return item;
        }

        private void OnDamaged(ConvoyModule m, int amount, DamageCause cause)
        {
            if (cause == DamageCause.Splash) _lastSplashed.Add(m.Index);
            if (cause == DamageCause.Projectile && m.IsAlive) Burst(_hit, PositionOf(m.Index));
        }

        private void OnDestroyed(ConvoyModule m, DamageCause cause)
        {
            Burst(_explosion, PositionOf(m.Index));
            _haptics.Play(m.Kind == ModuleKind.WeakPoint ? HapticKind.Medium : HapticKind.Light);
        }

        private void OnChain(ConvoyModule source, int hits)
        {
            var i = source.Index;
            Vector2 a = default, b = default;
            var count = 0;
            if (_lastSplashed.Contains(i - 1)) { a = PositionOf(i - 1); count++; }
            if (_lastSplashed.Contains(i + 1))
            {
                if (count == 0) a = PositionOf(i + 1); else b = PositionOf(i + 1);
                count++;
            }
            _lastSplashed.Clear();
            _pulses.Add(_pulse.Spawn(new VfxPulse.PulseArgs(PositionOf(i), a, b, count)));
            _haptics.Play(HapticKind.Medium);
        }

        // Modules that took splash in the current chain reaction (filled by ModuleDamaged, consumed by ChainReaction).
        private readonly HashSet<int> _lastSplashed = new HashSet<int>();

        private void OnFired()
        {
            var pivot = (Vector2)_level.TurretPivot.position;
            var flash = Burst(_muzzle, _turretView.MuzzlePosition(pivot));
            flash.transform.up = _turret.AimDirection; // muzzle frames point up
        }
    }
}
