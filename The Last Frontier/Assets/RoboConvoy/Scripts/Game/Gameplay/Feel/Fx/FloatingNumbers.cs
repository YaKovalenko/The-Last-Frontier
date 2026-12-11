using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class FloatingNumbers
    {
        private const float CharWidth = 0.24f;

        private readonly FeelSettings _settings;
        private readonly Camera _camera;
        private readonly List<FloatingText> _pool = new List<FloatingText>();

        public FloatingNumbers(FeelSettings settings, Camera camera)
        {
            _settings = settings;
            _camera = camera;
        }

        public void Show(Vector2 at, string value, Color color, float scale)
        {
            AudioService.Instance?.Play("sfx_damage_number", 0.15f, 0.12f, 0.08f);
            if (_settings.NumberPrefab == null) return;
            Take().Show(KeepOnScreen(at, value.Length * CharWidth * scale), value, color, scale);
        }

        private Vector2 KeepOnScreen(Vector2 at, float halfWidth)
        {
            var halfView = _camera.orthographicSize * _camera.aspect;
            var cx = _camera.transform.position.x;
            var room = Mathf.Max(0f, halfView - halfWidth);
            return new Vector2(Mathf.Clamp(at.x, cx - room, cx + room), at.y);
        }

        private FloatingText Take()
        {
            foreach (var item in _pool)
                if (item.IsDone) return item;
            var created = Object.Instantiate(_settings.NumberPrefab, _settings.Root);
            _pool.Add(created);
            return created;
        }
    }
}
