using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class ProjectileSystem
    {
        private readonly Projectile.Pool _pool;
        private readonly Camera _camera;
        private readonly List<Projectile> _active = new List<Projectile>(32);
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[8];
        private ContactFilter2D _filter;

        public int ActiveCount => _active.Count;

        public ProjectileSystem(Projectile.Pool pool, Camera camera)
        {
            _pool = pool;
            _camera = camera;
            _filter = new ContactFilter2D { useTriggers = true, useLayerMask = true };
            _filter.SetLayerMask(LayerMask.GetMask("Enemy"));
        }

        public void Spawn(ProjectileShot shot) => _active.Add(_pool.Spawn(shot));

        public void Tick(float dt)
        {
            var bounds = WorldBounds(1.5f);
            for (var i = _active.Count - 1; i >= 0; i--)
                if (!Step(_active[i], dt, bounds)) Despawn(i);
        }

        private bool Step(Projectile p, float dt, Rect bounds)
        {
            var distance = p.Speed * dt;
            if (TryHit(p, distance, out var target))
            {
                target.ApplyDamage(p.Damage);
                return false;
            }
            p.Advance(p.Position + p.Direction * distance, dt);
            return !p.Expired && bounds.Contains(p.Position);
        }

        public void Clear()
        {
            for (var i = _active.Count - 1; i >= 0; i--) Despawn(i);
        }

        private bool TryHit(Projectile p, float distance, out IDamageable target)
        {
            var count = Physics2D.CircleCast(p.Position, p.Radius, p.Direction, _filter, _hits, distance);
            target = null;
            var best = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                if (_hits[i].distance >= best || !TryDamageable(_hits[i].collider, out var d)) continue;
                best = _hits[i].distance;
                target = d;
            }
            return target != null;
        }

        private static bool TryDamageable(Collider2D collider, out IDamageable damageable)
        {
            if (!collider.TryGetComponent(out damageable)) damageable = collider.GetComponentInParent<IDamageable>();
            return damageable != null && damageable.IsAlive;
        }

        private void Despawn(int index)
        {
            var p = _active[index];
            _active.RemoveAt(index);
            _pool.Despawn(p);
        }

        private Rect WorldBounds(float margin)
        {
            var h = _camera.orthographicSize;
            var w = h * _camera.aspect;
            var c = (Vector2)_camera.transform.position;
            return new Rect(c.x - w - margin, c.y - h - margin, (w + margin) * 2f, (h + margin) * 2f);
        }
    }
}
