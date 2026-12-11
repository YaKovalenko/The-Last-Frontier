using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class FlipbookPlayer : ITickable
    {
        private const int DefaultOrder = 2300;

        private readonly FxSprites _sprites;
        private readonly List<Flipbook> _active = new List<Flipbook>();

        public FlipbookPlayer(FxSprites sprites) => _sprites = sprites;

        public void Play(string name, Sprite[] frames, Vector2 at, float width, float life, Vector2 rise, int order = DefaultOrder)
        {
            if (frames == null || frames.Length == 0 || frames[0] == null) return;
            var sr = _sprites.Create(name, frames[0], width, order);
            sr.transform.position = at;
            _active.Add(new Flipbook(sr, frames, life, rise));
        }

        public void Tick()
        {
            var dt = Time.deltaTime;
            for (var i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].Step(dt)) continue;
                Object.Destroy(_active[i].Renderer.gameObject);
                _active.RemoveAt(i);
            }
        }

        private class Flipbook
        {
            private readonly Sprite[] _frames;
            private readonly float _life;
            private readonly Vector2 _rise;
            private float _age;

            public Flipbook(SpriteRenderer renderer, Sprite[] frames, float life, Vector2 rise)
            {
                Renderer = renderer;
                _frames = frames;
                _life = life;
                _rise = rise;
            }

            public SpriteRenderer Renderer { get; }

            public bool Step(float dt)
            {
                _age += dt;
                if (_age >= _life) return false;
                var k = _age / _life;
                Renderer.sprite = _frames[Mathf.Min(_frames.Length - 1, (int)(k * _frames.Length))];
                Renderer.transform.position += (Vector3)(_rise * dt);
                if (_frames.Length == 1) FadeAndGrow(k, dt);
                return true;
            }

            private void FadeAndGrow(float k, float dt)
            {
                var c = Renderer.color;
                c.a = 1f - k * k;
                Renderer.color = c;
                Renderer.transform.localScale *= 1f + dt * 0.4f;
            }
        }
    }
}
