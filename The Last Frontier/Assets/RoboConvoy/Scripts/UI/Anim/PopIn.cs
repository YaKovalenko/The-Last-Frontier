using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// Panel entrance each time it is enabled: fade in + overshoot scale; children listed in <see cref="stagger"/>
    /// pop one after another (buttons). Unscaled time, so it plays over a paused game.
    /// </summary>
    public sealed class PopIn : MonoBehaviour
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private RectTransform[] stagger = new RectTransform[0];
        [SerializeField] private float duration = 0.32f;
        [SerializeField] private float staggerDelay = 0.07f;
        [SerializeField] private float fromScale = 0.82f;

        private CanvasGroup _group;
        private Vector3[] _base;
        private Vector3 _targetBase;
        private float _age;
        private bool _captured;
        private RectTransform[] _followers = new RectTransform[0];
        private Vector2[] _followPos;
        private Vector3[] _followScale;

        private void Capture()
        {
            if (_captured) return;
            _captured = true;
            _group = GetComponent<CanvasGroup>();
            if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
            if (target != null) _targetBase = target.localScale;
            _base = new Vector3[stagger.Length];
            for (var i = 0; i < stagger.Length; i++) _base[i] = stagger[i] != null ? stagger[i].localScale : Vector3.one;
            // Everything else on the screen that belongs to the panel (rows, titles, badges, icons) is a sibling of it:
            // scale those around the panel centre too, or they drift against the panel while it pops.
            var list = new System.Collections.Generic.List<RectTransform>();
            foreach (Transform c in transform)
            {
                if (!(c is RectTransform rt) || rt == target || System.Array.IndexOf(stagger, rt) >= 0) continue;
                if (rt.anchorMin != rt.anchorMax) continue; // full-screen backgrounds / dims
                if (rt.name == "BackFill") continue;
                list.Add(rt);
            }
            _followers = list.ToArray();
            _followPos = new Vector2[_followers.Length];
            _followScale = new Vector3[_followers.Length];
            for (var i = 0; i < _followers.Length; i++) { _followPos[i] = _followers[i].anchoredPosition; _followScale[i] = _followers[i].localScale; }
        }

        private void OnEnable()
        {
            Capture();
            _age = 0f;
            Apply();
        }

        private void Update()
        {
            if (_age > duration * 1.5f + staggerDelay * stagger.Length) return;
            _age += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
            Apply();
        }

        private void Apply()
        {
            _group.alpha = Mathf.Clamp01(_age / (duration * 0.6f));
            var s = Mathf.LerpUnclamped(fromScale, 1f, BackOut(_age / duration));
            if (target != null) target.localScale = _targetBase * s;
            if (target != null)
            {
                var centre = target.anchoredPosition;
                for (var i = 0; i < _followers.Length; i++)
                {
                    _followers[i].anchoredPosition = centre + (_followPos[i] - centre) * s;
                    var press = _followers[i].GetComponent<PressScale>();
                    if (press != null) press.Entrance = s; // PressScale owns localScale; never write it directly
                    else _followers[i].localScale = _followScale[i] * s;
                }
            }
            for (var i = 0; i < stagger.Length; i++)
            {
                if (stagger[i] == null) continue;
                var t = (_age - duration * 0.5f - staggerDelay * i) / duration;
                var k = BackOut(t);
                var press = stagger[i].GetComponent<PressScale>();
                if (press != null) press.Entrance = k;
                else stagger[i].localScale = _base[i] * k;
            }
        }

        /// <summary>Ease with a small overshoot; clamps to [0,1] input.</summary>
        public static float BackOut(float t)
        {
            t = Mathf.Clamp01(t);
            const float c1 = 1.70158f, c3 = c1 + 1f;
            var u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
