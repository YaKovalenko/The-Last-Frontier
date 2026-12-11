using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class ReactorHitAnimation : IInitializable, ITickable
    {
        private readonly FeelSettings _settings;
        private readonly FxSprites _sprites;
        private readonly ConvoyPositions _positions;
        private SpriteRenderer _renderer;
        private float _age = -1f;
        private float _stopAt = -1f;

        public ReactorHitAnimation(FeelSettings settings, FxSprites sprites, ConvoyPositions positions)
        {
            _settings = settings;
            _sprites = sprites;
            _positions = positions;
        }

        public void Initialize()
        {
            var frames = _settings.ReactorHitFrames;
            if (frames.Length == 0) return;
            _renderer = _sprites.Create("ReactorHit", frames[0], _settings.ReactorHitWidth, 9);
            _renderer.enabled = false;
        }

        public void Play(float duration)
        {
            if (_renderer == null) return;
            _renderer.transform.position = _positions.Reactor(0.5f);
            _renderer.enabled = true;
            _age = 0f;
            _stopAt = duration;
        }

        public void Tick()
        {
            if (_age < 0f) return;
            _age += Time.unscaledDeltaTime;
            var frames = _settings.ReactorHitFrames;
            _renderer.sprite = frames[(int)(_age * _settings.FrameRate) % frames.Length];
            if (_stopAt > 0f && _age >= _stopAt) Stop();
        }

        private void Stop()
        {
            _age = -1f;
            _renderer.enabled = false;
        }
    }
}
