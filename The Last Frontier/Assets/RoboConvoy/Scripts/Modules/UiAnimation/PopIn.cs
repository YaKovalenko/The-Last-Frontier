using UnityEngine;

namespace RoboConvoy
{
    public class PopIn : MonoBehaviour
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
            CaptureFollowers();
        }

        private void CaptureFollowers()
        {
            _followers = FindFollowers();
            _followPos = new Vector2[_followers.Length];
            _followScale = new Vector3[_followers.Length];
            for (var i = 0; i < _followers.Length; i++)
            {
                _followPos[i] = _followers[i].anchoredPosition;
                _followScale[i] = _followers[i].localScale;
            }
        }

        private RectTransform[] FindFollowers()
        {
            var list = new System.Collections.Generic.List<RectTransform>();
            foreach (Transform c in transform)
                if (c is RectTransform rt && IsFollower(rt)) list.Add(rt);
            return list.ToArray();
        }

        private bool IsFollower(RectTransform rt) =>
            rt != target && System.Array.IndexOf(stagger, rt) < 0 && rt.anchorMin == rt.anchorMax && rt.name != "BackFill";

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
            if (target != null) ApplyPanel(s);
            for (var i = 0; i < stagger.Length; i++)
                if (stagger[i] != null) Scale(stagger[i], _base[i], BackOut((_age - duration * 0.5f - staggerDelay * i) / duration));
        }

        private void ApplyPanel(float s)
        {
            target.localScale = _targetBase * s;
            var centre = target.anchoredPosition;
            for (var i = 0; i < _followers.Length; i++)
            {
                _followers[i].anchoredPosition = centre + (_followPos[i] - centre) * s;
                Scale(_followers[i], _followScale[i], s);
            }
        }

        private static void Scale(RectTransform rt, Vector3 baseScale, float k)
        {
            var press = rt.GetComponent<PressScale>();
            if (press != null) press.Entrance = k;
            else rt.localScale = baseScale * k;
        }

        public static float BackOut(float t)
        {
            t = Mathf.Clamp01(t);
            const float c1 = 1.70158f, c3 = c1 + 1f;
            var u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
