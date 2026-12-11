using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// Root of a level prefab. The route is the ordered children of <see cref="route"/> (move them in the Scene view);
    /// the road and arrows follow automatically via <see cref="RouteVisual"/>. Turret and reactor are plain children.
    /// </summary>
    [ExecuteAlways]
    public sealed class LevelDefinition : MonoBehaviour
    {
        [SerializeField] private LevelConfig config;
        [SerializeField] private Transform route;
        [SerializeField] private Transform turretPivot;
        [SerializeField] private TurretView turretView;
        [SerializeField] private Transform reactor;
        [SerializeField] private Transform convoyRoot;
        [SerializeField] private RouteVisual routeVisual;

        private readonly List<Vector2> _points = new List<Vector2>();

        public LevelConfig Config => config;
        public Transform TurretPivot => turretPivot;
        public TurretView TurretView => turretView;
        public Transform Reactor => reactor;
        public Transform ConvoyRoot => convoyRoot;

        public IReadOnlyList<Vector2> PathPoints
        {
            get
            {
                _points.Clear();
                if (route != null)
                    foreach (Transform p in route) _points.Add(p.position);
                return _points;
            }
        }

        public PathProvider BuildPath() => new PathProvider(new List<Vector2>(PathPoints));

        public void ApplyRouteVisual(PathProvider path)
        {
            if (routeVisual != null) routeVisual.Rebuild(path);
        }

        private int _routeHash;

        private void OnEnable() => RefreshVisual(force: true);

        private void LateUpdate()
        {
            if (!Application.isPlaying) RefreshVisual(force: false);
        }

        private void RefreshVisual(bool force)
        {
            var pts = PathPoints;
            if (pts.Count < 2) return;
            var hash = 17;
            foreach (var p in pts) hash = hash * 31 + p.GetHashCode();
            if (!force && hash == _routeHash) return;
            _routeHash = hash;
            ApplyRouteVisual(BuildPath());
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            var pts = PathPoints;
            if (pts.Count < 2) return;
            var poly = BuildPath().Polyline;
            Gizmos.color = Color.cyan;
            for (var i = 1; i < poly.Count; i++) Gizmos.DrawLine(poly[i - 1], poly[i]);
            Gizmos.color = Color.yellow;
            foreach (var p in PathPoints) Gizmos.DrawWireSphere(p, 0.15f);
        }
#endif
    }
}
