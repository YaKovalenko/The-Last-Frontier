using UnityEngine;

namespace RoboConvoy
{
    public class ReactorDestruction
    {
        private static readonly Color Burnt = new Color(0.35f, 0.3f, 0.3f);
        private static readonly Vector2[] BlastOffsets = { new Vector2(0f, 0.4f), new Vector2(-0.6f, 0.1f), new Vector2(0.6f, 0.2f) };

        private readonly LevelDefinition _level;
        private readonly VfxService _vfx;
        private readonly FeelSettings _settings;
        private readonly ReactorHitAnimation _hit;
        private readonly AudioService _audio;

        public ReactorDestruction(LevelDefinition level, VfxService vfx, FeelSettings settings, ReactorHitAnimation hit, AudioService audio)
        {
            _level = level;
            _vfx = vfx;
            _settings = settings;
            _hit = hit;
            _audio = audio;
        }

        public void Play()
        {
            var at = (Vector2)_level.Reactor.position;
            foreach (var offset in BlastOffsets) _vfx.Explode(at + offset);
            _settings.Shake?.Add(_settings.ChainShake * 1.6f);
            _audio.Play("sfx_weak_explode", 1f, 0f, 0f);
            Burn(_level.Reactor);
            _hit.Play(-1f);
        }

        private static void Burn(Transform reactor)
        {
            foreach (var pulse in reactor.GetComponentsInChildren<IdlePulse>()) pulse.enabled = false;
            foreach (var sr in reactor.GetComponentsInChildren<SpriteRenderer>())
                if (sr.name != "Glow") sr.color = Burnt;
                else sr.enabled = false;
        }
    }
}
