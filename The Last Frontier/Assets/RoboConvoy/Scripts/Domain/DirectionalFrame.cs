using UnityEngine;

namespace RoboConvoy
{
    public static class DirectionalFrame
    {
        public const int Count = 16;
        public const float Step = 360f / Count;

        public static float Angle(Vector2 dir, float angleOffset, bool clockwise)
        {
            var a = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
            if (!clockwise) a = -a;
            return Mathf.Repeat(a + angleOffset, 360f);
        }

        public static int Index(Vector2 dir, float angleOffset, bool clockwise) =>
            Mathf.RoundToInt(Angle(dir, angleOffset, clockwise) / Step) % Count;

        public static int IndexWithHysteresis(Vector2 dir, float angleOffset, bool clockwise, int previous, float hysteresis)
        {
            if (dir.sqrMagnitude < 1e-8f) return previous;
            var angle = Angle(dir, angleOffset, clockwise);
            if (previous >= 0)
            {
                var delta = Mathf.Abs(Mathf.DeltaAngle(angle, previous * Step));
                if (delta <= Step * 0.5f + hysteresis) return previous;
            }
            return Mathf.RoundToInt(angle / Step) % Count;
        }
    }
}
