using UnityEngine;

namespace RoboConvoy
{
    public static class AimMath
    {
        public const float MinAimDistance = 0.05f;

        public static Vector2 Direction(Vector2 pivot, Vector2 target, Vector2 previous)
        {
            var d = target - pivot;
            return d.sqrMagnitude < MinAimDistance * MinAimDistance ? previous : d.normalized;
        }

        public static bool ScreenToPlane(Camera camera, Vector2 screen, out Vector2 world)
        {
            var ray = camera.ScreenPointToRay(screen);
            if (Mathf.Abs(ray.direction.z) < 1e-6f)
            {
                world = default;
                return false;
            }
            var t = -ray.origin.z / ray.direction.z;
            var p = ray.origin + ray.direction * t;
            world = new Vector2(p.x, p.y);
            return true;
        }
    }
}
