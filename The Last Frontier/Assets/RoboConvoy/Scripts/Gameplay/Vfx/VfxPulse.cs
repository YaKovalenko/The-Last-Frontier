using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Weak point chain reaction visual: an expanding electric ring at the source plus jagged zaps to the
    /// neighbours that took splash damage. Shows the cause of damage; purely visual.
    /// </summary>
    public sealed class VfxPulse : MonoBehaviour
    {
        public const int MaxTargets = 2;

        [SerializeField] private SpriteRenderer ring;
        [SerializeField] private Sprite[] ringFrames = new Sprite[0];
        [SerializeField] private LineRenderer[] zaps = new LineRenderer[MaxTargets];
        [SerializeField] private float duration = 0.45f;
        [SerializeField] private float startScale = 0.4f;
        [SerializeField] private float endScale = 4f;
        [SerializeField] private int zapSegments = 7;
        [SerializeField] private float zapJitter = 0.18f;

        private float _age;
        private Color _ringColor;
        private Color _zapColor;

        public bool IsDone => _age >= duration;

        private void Awake()
        {
            _ringColor = ring.color;
            if (zaps.Length > 0 && zaps[0] != null) _zapColor = zaps[0].startColor;
        }

        private void Play(PulseArgs args)
        {
            _age = 0f;
            transform.position = args.Source;
            ring.transform.localScale = Vector3.one * startScale;
            for (var i = 0; i < zaps.Length; i++)
            {
                var has = i < args.TargetCount;
                zaps[i].enabled = has;
                if (has) BuildZap(zaps[i], args.Source, i == 0 ? args.TargetA : args.TargetB);
            }
            Apply(0f);
        }

        private void BuildZap(LineRenderer line, Vector2 from, Vector2 to)
        {
            line.positionCount = zapSegments + 1;
            var normal = Vector2.Perpendicular((to - from).normalized);
            for (var i = 0; i <= zapSegments; i++)
            {
                var t = i / (float)zapSegments;
                var jitter = i == 0 || i == zapSegments ? 0f : Random.Range(-zapJitter, zapJitter);
                line.SetPosition(i, Vector2.Lerp(from, to, t) + normal * jitter);
            }
        }

        private void Update()
        {
            if (IsDone) return;
            _age += Time.deltaTime;
            Apply(Mathf.Clamp01(_age / duration));
        }

        private void Apply(float t)
        {
            var eased = 1f - (1f - t) * (1f - t);
            ring.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, eased);
            if (ringFrames.Length > 0) ring.sprite = ringFrames[Mathf.Min(ringFrames.Length - 1, (int)(t * ringFrames.Length))];
            var c = _ringColor;
            c.a *= 1f - t;
            ring.color = c;
            var z = _zapColor;
            z.a *= 1f - t;
            foreach (var zap in zaps) zap.startColor = zap.endColor = z;
        }

        public readonly struct PulseArgs
        {
            public readonly Vector2 Source, TargetA, TargetB;
            public readonly int TargetCount;

            public PulseArgs(Vector2 source, Vector2 a, Vector2 b, int count)
            {
                Source = source; TargetA = a; TargetB = b; TargetCount = count;
            }
        }

        public sealed class Pool : MonoMemoryPool<PulseArgs, VfxPulse>
        {
            protected override void Reinitialize(PulseArgs args, VfxPulse item) => item.Play(args);
        }
    }
}
