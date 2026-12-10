using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Pooled projectile. Movement and hit detection are driven by ProjectileSystem.Tick (no own Update),
    /// using a CircleCast sweep over the travelled segment so fast shots can't tunnel through thin colliders.
    /// </summary>
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField] private float radius = 0.08f;
        [SerializeField] private TrailRenderer trail;

        private ProjectileShot _shot;
        private float _age;

        public float Radius => radius;
        public Vector2 Position { get; private set; }
        public Vector2 Direction => _shot.Direction;
        public float Speed => _shot.Speed;
        public int Damage => _shot.Damage;
        public bool Expired => _age >= _shot.Lifetime;

        private void Launch(ProjectileShot shot)
        {
            _shot = shot;
            _age = 0f;
            Position = shot.Position;
            transform.position = shot.Position;
            transform.up = shot.Direction;
            if (trail != null) trail.Clear();
        }

        public void Advance(Vector2 to, float dt)
        {
            Position = to;
            transform.position = to;
            _age += dt;
        }

        public sealed class Pool : MonoMemoryPool<ProjectileShot, Projectile>
        {
            protected override void Reinitialize(ProjectileShot shot, Projectile item) => item.Launch(shot);

            protected override void OnDespawned(Projectile item)
            {
                if (item.trail != null) item.trail.Clear();
                base.OnDespawned(item);
            }
        }
    }
}
