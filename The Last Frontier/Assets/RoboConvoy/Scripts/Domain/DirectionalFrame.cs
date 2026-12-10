using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// 16-direction frame selection. Canonical: index 0 = +Y (up), clockwise, 22.5° steps.
    /// angleOffset maps canonical order onto a sprite sheet's order (Art Pack v0.2 sheets: offset 180, i.e. frame 0 faces down).
    /// </summary>
    public static class DirectionalFrame
    {
        public const int Count = 16;
        public const float Step = 360f / Count;

        public static float Angle(Vector2 dir, float angleOffset, bool clockwise)
        {
            var a = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg; // 0 = up, +90 = right (clockwise)
            if (!clockwise) a = -a;
            return Mathf.Repeat(a + angleOffset, 360f);
        }

        public static int Index(Vector2 dir, float angleOffset, bool clockwise) =>
            Mathf.RoundToInt(Angle(dir, angleOffset, clockwise) / Step) % Count;

        /// <summary>
        /// Same as Index but keeps <paramref name="previous"/> while the angle stays within its sector
        /// widened by <paramref name="hysteresis"/> degrees. Zero-length direction keeps previous.
        /// </summary>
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
