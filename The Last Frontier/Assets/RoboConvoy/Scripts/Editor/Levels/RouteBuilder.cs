using UnityEngine;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class RouteBuilder
    {
        public static Transform Create(Transform root, Vector2[] points)
        {
            var route = NewChild("Route", root).transform;
            SetPoints(route, points);
            return route;
        }

        public static void Replace(Transform route, Vector2[] points)
        {
            for (var i = route.childCount - 1; i >= 0; i--) Object.DestroyImmediate(route.GetChild(i).gameObject);
            SetPoints(route, points);
        }

        private static void SetPoints(Transform route, Vector2[] points)
        {
            for (var i = 0; i < points.Length; i++)
                NewChild($"P{i:00}", route).transform.localPosition = RefToWorld(points[i].x, points[i].y);
        }
    }
}
