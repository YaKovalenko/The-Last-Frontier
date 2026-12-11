using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class PathProvider
    {
        private readonly Vector2[] _points;
        private readonly float[] _cumulative;

        public float Length { get; }
        public IReadOnlyList<Vector2> Polyline => _points;

        public PathProvider(IReadOnlyList<Vector2> controlPoints, int samplesPerSegment = 16)
        {
            if (controlPoints == null || controlPoints.Count < 2)
                throw new System.ArgumentException("Path needs at least 2 control points.");

            _points = Densify(controlPoints, Mathf.Max(1, samplesPerSegment));
            _cumulative = new float[_points.Length];
            for (var i = 1; i < _points.Length; i++)
                _cumulative[i] = _cumulative[i - 1] + Vector2.Distance(_points[i - 1], _points[i]);
            Length = _cumulative[_cumulative.Length - 1];
        }

        public Vector2 SamplePosition(float distance)
        {
            if (distance <= 0f) return _points[0] + EntryTangent * distance;
            if (distance >= Length) return _points[_points.Length - 1] + ExitTangent * (distance - Length);

            var i = FindSegment(distance);
            var segLen = _cumulative[i + 1] - _cumulative[i];
            var t = segLen > 1e-6f ? (distance - _cumulative[i]) / segLen : 0f;
            return Vector2.LerpUnclamped(_points[i], _points[i + 1], t);
        }

        public Vector2 SampleTangent(float distance)
        {
            if (distance <= 0f) return EntryTangent;
            if (distance >= Length) return ExitTangent;
            var i = FindSegment(distance);
            return Direction(_points[i], _points[i + 1], EntryTangent);
        }

        private Vector2 EntryTangent => Direction(_points[0], _points[1], Vector2.down);
        private Vector2 ExitTangent => Direction(_points[_points.Length - 2], _points[_points.Length - 1], Vector2.down);

        private static Vector2 Direction(Vector2 a, Vector2 b, Vector2 fallback)
        {
            var d = b - a;
            return d.sqrMagnitude > 1e-10f ? d.normalized : fallback;
        }

        private int FindSegment(float distance)
        {
            int lo = 0, hi = _cumulative.Length - 2;
            while (lo < hi)
            {
                var mid = (lo + hi + 1) >> 1;
                if (_cumulative[mid] <= distance) lo = mid; else hi = mid - 1;
            }
            return lo;
        }

        private static Vector2[] Densify(IReadOnlyList<Vector2> cp, int samples)
        {
            if (cp.Count == 2) return new[] { cp[0], cp[1] };

            var result = new List<Vector2>((cp.Count - 1) * samples + 1);
            for (var i = 0; i < cp.Count - 1; i++) AddSegment(result, cp, i, samples);
            result.Add(cp[cp.Count - 1]);
            return result.ToArray();
        }

        private static void AddSegment(List<Vector2> result, IReadOnlyList<Vector2> cp, int i, int samples)
        {
            var p0 = cp[Mathf.Max(i - 1, 0)];
            var p3 = cp[Mathf.Min(i + 2, cp.Count - 1)];
            for (var s = 0; s < samples; s++)
                result.Add(CatmullRom(p0, cp[i], cp[i + 1], p3, s / (float)samples));
        }

        private static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            var t2 = t * t;
            var t3 = t2 * t;
            return 0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }
    }
}
