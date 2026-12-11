using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Looping "breathing" scale/alpha for sprites and UI graphics (reactor glow, play button, markers).</summary>
    public sealed class IdlePulse : MonoBehaviour
    {
        [SerializeField] private float speed = 2.5f;
        [SerializeField] private float scaleAmount = 0.04f;
        [Range(0f, 1f)] [SerializeField] private float alphaAmount;
        [SerializeField] private bool unscaledTime = true;

        private Vector3 _baseScale;
        private float _baseAlpha = 1f;
        private SpriteRenderer _sprite;
        private Graphic _graphic;
        private float _phase;
        private bool _scaledByPress;

        /// <summary>Current scale multiplier; PressScale on the same object applies it (so both can animate).</summary>
        public float Factor { get; private set; } = 1f;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _sprite = GetComponent<SpriteRenderer>();
            _graphic = GetComponent<Graphic>();
            if (_sprite != null) _baseAlpha = _sprite.color.a;
            else if (_graphic != null) _baseAlpha = _graphic.color.a;
            _phase = Random.value * Mathf.PI * 2f;
            _scaledByPress = GetComponent<PressScale>() != null;
        }

        private void OnDisable() { if (_baseScale != Vector3.zero) transform.localScale = _baseScale; }

        private void Update()
        {
            var t = (unscaledTime ? Time.unscaledTime : Time.time) * speed + _phase;
            var s = Mathf.Sin(t);
            Factor = 1f + s * scaleAmount;
            if (!_scaledByPress) transform.localScale = _baseScale * Factor;
            if (alphaAmount <= 0f) return;
            var a = _baseAlpha * (1f - alphaAmount * (0.5f + 0.5f * s));
            if (_sprite != null) { var c = _sprite.color; c.a = a; _sprite.color = c; }
            else if (_graphic != null) { var c = _graphic.color; c.a = a; _graphic.color = c; }
        }
    }
}
