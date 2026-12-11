using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class RocketFx : IInitializable, ITickable, IDisposable
    {
        private const float ArcHeight = 1.2f;

        private readonly RocketAbility _ability;
        private readonly FeelSettings _settings;
        private readonly FxSprites _sprites;
        private readonly FlipbookPlayer _flipbooks;
        private readonly ConvoyPositions _positions;
        private readonly TurretMuzzle _muzzle;
        private readonly List<Rocket> _rockets = new List<Rocket>();

        public RocketFx(RocketAbility rockets, FeelSettings settings, FxSprites sprites, FlipbookPlayer flipbooks,
            ConvoyPositions positions, TurretMuzzle muzzle)
        {
            _ability = rockets;
            _settings = settings;
            _sprites = sprites;
            _flipbooks = flipbooks;
            _positions = positions;
            _muzzle = muzzle;
        }

        public void Initialize() => _ability.Launched += OnLaunched;

        public void Dispose() => _ability.Launched -= OnLaunched;

        private void OnLaunched(int target)
        {
            if (_settings.RocketSprite == null) return;
            var from = _muzzle.Position;
            var sr = _sprites.Create("Rocket", _settings.RocketSprite, _settings.RocketWidth, 2200);
            sr.color = FeelColors.Rocket;
            sr.transform.position = from;
            _rockets.Add(new Rocket { Body = sr.transform, Renderer = sr, From = from, Target = target });
        }

        public void Tick()
        {
            var dt = Time.deltaTime;
            for (var i = _rockets.Count - 1; i >= 0; i--)
            {
                if (Fly(_rockets[i], dt)) continue;
                Explode(_rockets[i]);
                _rockets.RemoveAt(i);
            }
        }

        private bool Fly(Rocket rocket, float dt)
        {
            rocket.Age += dt;
            var k = Mathf.Clamp01(rocket.Age / _ability.FlightTime);
            var to = _positions.Exists(rocket.Target) ? _positions.Module(rocket.Target) : rocket.From;
            var p = Vector2.Lerp(rocket.From, to, k) + Vector2.up * Mathf.Sin(k * Mathf.PI) * ArcHeight;
            Face(rocket.Body, p - (Vector2)rocket.Body.position);
            rocket.Body.position = p;
            return k < 1f;
        }

        private static void Face(Transform body, Vector2 dir)
        {
            if (dir.sqrMagnitude <= 1e-6f) return;
            body.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
        }

        private void Explode(Rocket rocket)
        {
            var at = rocket.Body.position;
            _sprites.Release(rocket.Renderer);
            _flipbooks.Play("RocketBoom", _settings.RocketExplosion, at, _settings.RocketExplosionWidth, 0.5f, Vector2.zero);
            _settings.Shake?.Add(_settings.KillShake);
        }

        private class Rocket
        {
            public Transform Body;
            public SpriteRenderer Renderer;
            public Vector2 From;
            public int Target;
            public float Age;
        }
    }
}
