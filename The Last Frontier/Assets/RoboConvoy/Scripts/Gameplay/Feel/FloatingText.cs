using TMPro;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>World-space number that pops, drifts up and fades. Reused by FeelDirector.</summary>
    public sealed class FloatingText : MonoBehaviour
    {
        [SerializeField] private TextMeshPro text;
        [SerializeField] private float lifetime = 0.7f;
        [SerializeField] private float rise = 0.9f;

        private float _age;
        private Vector3 _start;
        private Vector3 _baseScale;
        private Color _color;
        private float _scale = 1f;

        public bool IsDone => _age >= lifetime;

        private void Awake() => _baseScale = transform.localScale;

        public void Show(Vector2 at, string value, Color color, float scale)
        {
            gameObject.SetActive(true);
            _age = 0f;
            _start = new Vector3(at.x + Random.Range(-0.25f, 0.25f), at.y + 0.4f, 0f);
            _color = color;
            text.text = value;
            _scale = scale;
            Step(0f);
        }

        private void Update() => Step(Time.deltaTime);

        private void Step(float dt)
        {
            _age += dt;
            var t = Mathf.Clamp01(_age / lifetime);
            transform.position = _start + Vector3.up * (rise * (1f - (1f - t) * (1f - t)));
            var pop = t < 0.15f ? Mathf.Lerp(1.6f, 1f, t / 0.15f) : 1f;
            transform.localScale = _baseScale * (pop * _scale);
            var c = _color;
            c.a = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
            text.color = c;
            if (IsDone) gameObject.SetActive(false);
        }
    }
}
