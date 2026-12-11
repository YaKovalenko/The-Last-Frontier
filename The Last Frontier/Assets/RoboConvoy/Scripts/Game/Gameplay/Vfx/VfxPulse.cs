using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class VfxPulse : MonoBehaviour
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
        [Tooltip("Optional sprite arcs (stretched between source and target); when set, line zaps are hidden.")]
        [SerializeField] private SpriteRenderer[] arcs = new SpriteRenderer[0];
        [SerializeField] private Sprite[] arcFrames = new Sprite[0];
        [SerializeField] private float arcThickness = 1f;
        [SerializeField] private float arcFps = 24f;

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
            SetupZaps(args);
            SetupArcs(args);
            if (arcs.Length > 0 && arcFrames.Length > 0) foreach (var z in zaps) z.enabled = false;
            Apply(0f);
        }

        private void SetupZaps(PulseArgs args)
        {
            for (var i = 0; i < zaps.Length; i++)
            {
                var has = i < args.TargetCount;
                zaps[i].enabled = has;
                if (has) BuildZap(zaps[i], args.Source, i == 0 ? args.TargetA : args.TargetB);
            }
        }

        private void SetupArcs(PulseArgs args)
        {
            for (var i = 0; i < arcs.Length; i++)
            {
                var has = i < args.TargetCount && arcFrames.Length > 0;
                arcs[i].enabled = has;
                if (has) PlaceArc(arcs[i], args.Source, i == 0 ? args.TargetA : args.TargetB);
            }
        }

        private void PlaceArc(SpriteRenderer arc, Vector2 from, Vector2 to)
        {
            var d = to - from;
            arc.sprite = arcFrames[0];
            var size = arcFrames[0].bounds.size;
            arc.transform.position = (from + to) * 0.5f;
            arc.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            arc.transform.localScale = new Vector3(d.magnitude / size.x, arcThickness / size.y, 1f);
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
            ApplyRing(t);
            var z = _zapColor;
            z.a *= 1f - t;
            foreach (var zap in zaps) zap.startColor = zap.endColor = z;
            if (arcFrames.Length > 0) ApplyArcs(t);
        }

        private void ApplyRing(float t)
        {
            var eased = 1f - (1f - t) * (1f - t);
            ring.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, eased);
            if (ringFrames.Length > 0) ring.sprite = ringFrames[Mathf.Min(ringFrames.Length - 1, (int)(t * ringFrames.Length))];
            var c = _ringColor;
            c.a *= 1f - t;
            ring.color = c;
        }

        private void ApplyArcs(float t)
        {
            var frame = arcFrames[(int)(_age * arcFps) % arcFrames.Length];
            var color = new Color(1f, 1f, 1f, t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f);
            foreach (var arc in arcs)
            {
                if (!arc.enabled) continue;
                arc.sprite = frame;
                arc.color = color;
            }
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

        public class Pool : MonoMemoryPool<PulseArgs, VfxPulse>
        {
            protected override void Reinitialize(PulseArgs args, VfxPulse item) => item.Play(args);
        }
    }
}
