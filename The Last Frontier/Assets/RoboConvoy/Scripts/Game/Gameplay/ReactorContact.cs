using UnityEngine;

namespace RoboConvoy
{
    public static class ReactorContact
    {
        public const float Radius = 1.6f;
        private const float Step = 0.05f;

        public static float TravelLength(PathProvider path, Vector2 reactor)
        {
            var d = path.Length;
            while (d > 0f && Vector2.Distance(path.SamplePosition(d), reactor) < Radius) d -= Step;
            return d;
        }
    }
}
