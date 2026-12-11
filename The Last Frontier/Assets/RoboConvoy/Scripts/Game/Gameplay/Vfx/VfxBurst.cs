using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class VfxBurst : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] systems = new ParticleSystem[0];
        [SerializeField] private SpriteFlipbook[] flipbooks = new SpriteFlipbook[0];

        public bool IsDone
        {
            get
            {
                foreach (var ps in systems) if (ps.IsAlive(true)) return false;
                foreach (var fb in flipbooks) if (!fb.IsDone) return false;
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
            foreach (var fb in flipbooks) fb.Play();
        }

        private void StopAll()
        {
            foreach (var ps in systems) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (var fb in flipbooks) fb.Stop();
            transform.rotation = Quaternion.identity;
        }

        public class Pool : MonoMemoryPool<Vector2, VfxBurst>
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
