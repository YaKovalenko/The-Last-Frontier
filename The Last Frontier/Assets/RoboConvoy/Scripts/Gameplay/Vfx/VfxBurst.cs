using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>One-shot particle effect (hit sparks, explosion, muzzle flash). Pooled; VfxService despawns it when done.</summary>
    public sealed class VfxBurst : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] systems;

        public bool IsDone
        {
            get
            {
                foreach (var ps in systems) if (ps.IsAlive(true)) return false;
                return true;
            }
        }

        private void Play(Vector2 position)
        {
            transform.position = position;
            foreach (var ps in systems)
            {
                ps.Clear(true);
                ps.Play(true);
            }
        }

        private void StopAll()
        {
            foreach (var ps in systems) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public sealed class Pool : MonoMemoryPool<Vector2, VfxBurst>
        {
            protected override void Reinitialize(Vector2 position, VfxBurst item) => item.Play(position);

            protected override void OnDespawned(VfxBurst item)
            {
                item.StopAll();
                base.OnDespawned(item);
            }
        }
    }
}
