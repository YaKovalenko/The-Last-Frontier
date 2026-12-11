using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class DecalLayer : ITickable
    {
        private const float FadeTime = 0.6f;

        private readonly FxSprites _sprites;
        private readonly List<(SpriteRenderer sr, float age, float life)> _decals = new List<(SpriteRenderer, float, float)>();

        public DecalLayer(FxSprites sprites) => _sprites = sprites;

        public void Add(SpriteRenderer renderer, float life) => _decals.Add((renderer, 0f, life));

        public void Tick()
        {
            var dt = Time.deltaTime;
            for (var i = _decals.Count - 1; i >= 0; i--)
                if (!Step(i, dt)) Remove(i, _decals[i].sr);
        }

        private bool Step(int index, float dt)
        {
            var (sr, age, life) = _decals[index];
            age += dt;
            if (sr == null || age >= life) return false;
            SetAlpha(sr, Mathf.Clamp01((life - age) / FadeTime));
            _decals[index] = (sr, age, life);
            return true;
        }

        private void Remove(int index, SpriteRenderer sr)
        {
            _sprites.Release(sr);
            _decals.RemoveAt(index);
        }

        private static void SetAlpha(SpriteRenderer sr, float alpha)
        {
            var c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
}
