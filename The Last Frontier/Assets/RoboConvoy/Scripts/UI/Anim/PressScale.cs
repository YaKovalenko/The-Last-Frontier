using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Squash on press, springy release. Works while the game is paused (unscaled time).</summary>
    [RequireComponent(typeof(Button))]
    public sealed class PressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.9f;
        [SerializeField] private float stiffness = 380f;
        [SerializeField] private float damping = 18f;

        private Button _button;
        private IdlePulse _pulse;

        /// <summary>Extra multiplier driven by PopIn during a panel entrance.</summary>
        public float Entrance { get; set; } = 1f;
        private Vector3 _baseScale;
        private float _target = 1f, _value = 1f, _velocity;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _pulse = GetComponent<IdlePulse>();
            _baseScale = transform.localScale;
        }

        private void OnDisable()
        {
            _target = _value = 1f;
            _velocity = 0f;
            transform.localScale = _baseScale;
        }

        public void OnPointerDown(PointerEventData e) { if (_button.interactable) _target = pressedScale; }
        public void OnPointerUp(PointerEventData e) => _target = 1f;
        public void OnPointerExit(PointerEventData e) => _target = 1f;

        private void Update()
        {
            var dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
            _velocity += ((_target - _value) * stiffness - _velocity * damping) * dt;
            _value += _velocity * dt;
            transform.localScale = _baseScale * (_value * Entrance * (_pulse != null ? _pulse.Factor : 1f));
        }
    }
}
