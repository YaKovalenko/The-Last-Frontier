using System;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Fixed-position turret: aims at the held pointer and fires at LevelConfig.FireRate.</summary>
    public sealed class TurretController
    {
        private readonly TurretInput _input;
        private readonly Camera _camera;
        private readonly LevelDefinition _level;
        private readonly LevelConfig _config;
        private readonly ProjectileSystem _projectiles;
        private readonly TurretView _view;
        private readonly FireCooldown _cooldown;

        public Vector2 AimDirection { get; private set; } = Vector2.up;
        public event Action Fired;

        public TurretController(TurretInput input, Camera camera, LevelDefinition level, LevelConfig config,
            ProjectileSystem projectiles, TurretView view)
        {
            _input = input;
            _camera = camera;
            _level = level;
            _config = config;
            _projectiles = projectiles;
            _view = view;
            _cooldown = new FireCooldown(config.FireRate);
        }

        private Vector2 Pivot => _level.TurretPivot.position;

        public void Tick(float dt)
        {
            var held = _input.IsHeld;
            var target = Vector2.zero;
            if (held && AimMath.ScreenToPlane(_camera, _input.ScreenPosition, out target))
                AimDirection = AimMath.Direction(Pivot, target, AimDirection);

            _view.SetAiming(held, Pivot, AimDirection, target);

            var shots = _cooldown.Tick(dt, held);
            if (shots > 1) shots = 1; // never burst after a hitch
            for (var i = 0; i < shots; i++) Fire();
        }

        /// <summary>Stops the hold (pause/result); cooldown keeps its value.</summary>
        public void Stop() => _view.SetAiming(false, Pivot, AimDirection, Vector2.zero);

        private void Fire()
        {
            var muzzle = Pivot + AimDirection * _view.MuzzleDistance;
            _projectiles.Spawn(new ProjectileShot(muzzle, AimDirection, _config.ProjectileSpeed,
                _config.ProjectileDamage, _config.ProjectileLifetime));
            _view.OnFired();
            Fired?.Invoke();
        }
    }
}
