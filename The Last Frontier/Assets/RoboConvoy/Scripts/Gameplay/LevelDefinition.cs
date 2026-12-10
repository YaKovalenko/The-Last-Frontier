using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Scene-side level data: route control points (world XY), turret, reactor and spawn roots.</summary>
    public sealed class LevelDefinition : MonoBehaviour
    {
        [SerializeField] private List<Vector2> pathPoints = new List<Vector2>();
        [SerializeField] private Transform turretPivot;
        [SerializeField] private Transform reactor;
        [SerializeField] private Transform convoyRoot;
        [SerializeField] private LineRenderer[] routeLines = new LineRenderer[0];

        public IReadOnlyList<Vector2> PathPoints => pathPoints;
        public Transform TurretPivot => turretPivot;
        public Transform Reactor => reactor;
        public Transform ConvoyRoot => convoyRoot;

        public PathProvider BuildPath() => new PathProvider(pathPoints);

        /// <summary>Draws the route through the same sampled polyline used for movement (no visual drift).</summary>
        public void ApplyRouteVisual(PathProvider path)
        {
            var poly = path.Polyline;
            foreach (var line in routeLines)
            {
                if (line == null) continue;
                line.positionCount = poly.Count;
                for (var i = 0; i < poly.Count; i++) line.SetPosition(i, poly[i]);
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (pathPoints == null || pathPoints.Count < 2) return;
            var path = BuildPath();
            Gizmos.color = Color.cyan;
            var poly = path.Polyline;
            for (var i = 1; i < poly.Count; i++) Gizmos.DrawLine(poly[i - 1], poly[i]);
            Gizmos.color = Color.yellow;
            foreach (var p in pathPoints) Gizmos.DrawWireSphere(p, 0.15f);
        }

        private void OnValidate()
        {
            if (pathPoints != null && pathPoints.Count >= 2) ApplyRouteVisual(BuildPath());
        }
#endif
    }
}
