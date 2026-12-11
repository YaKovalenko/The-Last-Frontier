using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class TeslaFx : IInitializable, ITickable, IDisposable
    {
        private const int Segments = 6;
        private const float Jitter = 0.18f;
        private const float Duration = 0.28f;

        private readonly TeslaAbility _tesla;
        private readonly FeelSettings _settings;
        private readonly ConvoyPositions _positions;
        private readonly TurretMuzzle _muzzle;
        private readonly List<Vector2> _points = new List<Vector2>();
        private LineRenderer _bolt;
        private float _left;

        public TeslaFx(TeslaAbility tesla, FeelSettings settings, ConvoyPositions positions, TurretMuzzle muzzle)
        {
            _tesla = tesla;
            _settings = settings;
            _positions = positions;
            _muzzle = muzzle;
        }

        public void Initialize() => _tesla.Zapped += OnZapped;

        public void Dispose() => _tesla.Zapped -= OnZapped;

        private void OnZapped(IReadOnlyList<int> targets)
        {
            if (_bolt == null) _bolt = CreateBolt();
            _points.Clear();
            _points.Add(_muzzle.Position);
            foreach (var i in targets) _points.Add(_positions.Module(i));
            _left = Duration;
            _settings.Shake?.Add(_settings.KillShake * 0.5f);
        }

        private LineRenderer CreateBolt()
        {
            var go = new GameObject("TeslaBolt");
            go.transform.SetParent(_settings.Root, false);
            var bolt = go.AddComponent<LineRenderer>();
            Style(bolt);
            return bolt;
        }

        private void Style(LineRenderer bolt)
        {
            bolt.useWorldSpace = true;
            bolt.numCapVertices = 2;
            bolt.sortingOrder = 2150;
            bolt.sharedMaterial = _settings.BoltMaterial;
            bolt.textureMode = LineTextureMode.Stretch;
            bolt.widthMultiplier = 0.45f;
            bolt.startColor = bolt.endColor = _settings.BoltColor;
        }

        public void Tick()
        {
            if (_bolt == null) return;
            _left -= Time.deltaTime;
            _bolt.enabled = _left > 0f;
            if (_bolt.enabled) Draw();
        }

        private void Draw()
        {
            _bolt.positionCount = (_points.Count - 1) * Segments + 1;
            var n = 0;
            for (var s = 0; s < _points.Count - 1; s++)
                for (var j = 0; j < Segments; j++)
                    _bolt.SetPosition(n++, Jagged(_points[s], _points[s + 1], j));
            _bolt.SetPosition(n, _points[_points.Count - 1]);
        }

        private static Vector2 Jagged(Vector2 a, Vector2 b, int step)
        {
            var q = Vector2.Lerp(a, b, step / (float)Segments);
            if (step == 0) return q;
            return q + Vector2.Perpendicular((b - a).normalized) * UnityEngine.Random.Range(-Jitter, Jitter);
        }
    }
}
