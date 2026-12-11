using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class FloatingNumbers
    {
        private readonly FeelSettings _settings;
        private readonly List<FloatingText> _pool = new List<FloatingText>();

        public FloatingNumbers(FeelSettings settings) => _settings = settings;

        public void Show(Vector2 at, string value, Color color, float scale)
        {
            AudioService.Instance?.Play("sfx_damage_number", 0.15f, 0.12f, 0.08f);
            if (_settings.NumberPrefab == null) return;
            Take().Show(at, value, color, scale);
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
