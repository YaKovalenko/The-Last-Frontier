using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Trauma-based shake (offset grows with trauma²). Uses game time, so it freezes on pause.</summary>
    public sealed class CameraShake : MonoBehaviour
    {
        [SerializeField] private float maxOffset = 0.35f;
        [SerializeField] private float maxAngle = 1.5f;
        [SerializeField] private float decay = 1.8f;
        [SerializeField] private float frequency = 22f;

        private float _trauma;
        private Vector3 _basePos;
        private Quaternion _baseRot;

        private void Start()
        {
            _basePos = transform.localPosition;
            _baseRot = transform.localRotation;
        }

        public void Add(float amount) => _trauma = Mathf.Clamp01(_trauma + amount);

        private void LateUpdate()
        {
            if (_trauma <= 0f) return;
            _trauma = Mathf.Max(0f, _trauma - decay * Time.deltaTime);
            var s = _trauma * _trauma;
            var t = Time.time * frequency;
            var ox = (Mathf.PerlinNoise(t, 0.1f) * 2f - 1f) * maxOffset * s;
            var oy = (Mathf.PerlinNoise(0.7f, t) * 2f - 1f) * maxOffset * s;
            var a = (Mathf.PerlinNoise(t, 3.3f) * 2f - 1f) * maxAngle * s;
            transform.localPosition = _basePos + new Vector3(ox, oy, 0f);
            transform.localRotation = _baseRot * Quaternion.Euler(0f, 0f, a);
        }
    }
}
