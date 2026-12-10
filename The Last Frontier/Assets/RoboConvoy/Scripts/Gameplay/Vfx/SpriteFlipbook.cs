using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Plays a sprite-sheet animation once (explosion, muzzle flash, hit). Driven by VfxBurst; pooled with it.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Sprite[] frames = new Sprite[0];
        [SerializeField] private float framesPerSecond = 20f;

        private float _age = float.MaxValue;

        public bool IsDone => _age * framesPerSecond >= frames.Length;

        public void Play()
        {
            _age = 0f;
            target.enabled = frames.Length > 0;
            if (frames.Length > 0) target.sprite = frames[0];
        }

        public void Stop()
        {
            _age = float.MaxValue;
            target.enabled = false;
        }

        private void Update()
        {
            if (IsDone) { if (target.enabled) target.enabled = false; return; }
            _age += Time.deltaTime;
            var index = Mathf.FloorToInt(_age * framesPerSecond);
            if (index < frames.Length) target.sprite = frames[index];
            else target.enabled = false;
        }

        private void Reset() => target = GetComponent<SpriteRenderer>();
    }
}
