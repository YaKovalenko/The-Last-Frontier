using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// Draws the road (tiled LineRenderer) and direction chevrons along the route polyline.
    /// Arrows are rebuilt objects that are never saved, so editing the route can't leave stale ones behind.
    /// </summary>
    [ExecuteAlways]
    public sealed class RouteVisual : MonoBehaviour
    {
        [SerializeField] private LineRenderer road;
        [SerializeField] private Sprite arrowSprite;
        [SerializeField] private float arrowWidth = 0.65f;
        [SerializeField] private Color arrowColor = new Color(1f, 1f, 1f, 0.85f);
        [SerializeField] private int arrowSortingOrder = 2;
        [SerializeField] private float arrowSpacing = 3.4f;
        [SerializeField] private float firstArrowAt = 2.2f;
        [SerializeField] private float endMargin = 2f;
        [Tooltip("Arrows outside |x| < this are skipped (off-screen part of the road).")]
        [SerializeField] private float visibleHalfWidth = 5.3f;
        [Tooltip("Scrolls the chevrons along the road to show the travel direction.")]
        [SerializeField] private float arrowScrollSpeed = 0.6f;

        private readonly List<Transform> _arrows = new List<Transform>();
        private readonly List<float> _arrowDistance = new List<float>();
        private IReadOnlyList<Vector2> _poly;
        private float _length;

        public void Rebuild(PathProvider path)
        {
            _poly = path.Polyline;
            _length = 0f;
            for (var i = 1; i < _poly.Count; i++) _length += Vector2.Distance(_poly[i - 1], _poly[i]);

            if (road != null)
            {
                road.positionCount = _poly.Count;
                for (var i = 0; i < _poly.Count; i++) road.SetPosition(i, _poly[i]);
            }

            ClearArrows();
            if (arrowSprite == null) return;
            for (var d = firstArrowAt; d < _length - endMargin; d += arrowSpacing)
            {
                var go = new GameObject("Arrow") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = arrowSprite;
                sr.color = arrowColor;
                sr.sortingOrder = arrowSortingOrder;
                go.transform.localScale = Vector3.one * (arrowWidth / arrowSprite.bounds.size.x);
                _arrows.Add(go.transform);
                _arrowDistance.Add(d);
            }
            PlaceArrows(0f);
        }

        private void Update()
        {
            if (Application.isPlaying && _arrows.Count > 0) PlaceArrows(Time.time * arrowScrollSpeed);
        }

        private void PlaceArrows(float offset)
        {
            var span = _length - endMargin - firstArrowAt;
            for (var i = 0; i < _arrows.Count; i++)
            {
                var d = firstArrowAt + Mathf.Repeat(_arrowDistance[i] - firstArrowAt + offset, Mathf.Max(span, 0.01f));
                Sample(d, out var p, out var dir);
                var t = _arrows[i];
                t.position = p;
                t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
                // fade near both ends of the loop so the wrap-around is invisible
                var edge = Mathf.Min(d - firstArrowAt, firstArrowAt + span - d);
                var sr = t.GetComponent<SpriteRenderer>();
                var c = arrowColor;
                c.a *= Mathf.Clamp01(edge / 0.8f) * (Mathf.Abs(p.x) < visibleHalfWidth ? 1f : 0f);
                sr.color = c;
            }
        }

        private void Sample(float distance, out Vector2 point, out Vector2 dir)
        {
            var travelled = 0f;
            for (var i = 1; i < _poly.Count; i++)
            {
                var a = _poly[i - 1];
                var b = _poly[i];
                var seg = Vector2.Distance(a, b);
                if (travelled + seg >= distance && seg > 0f)
                {
                    point = Vector2.Lerp(a, b, (distance - travelled) / seg);
                    dir = (b - a) / seg;
                    return;
                }
                travelled += seg;
            }
            point = _poly[_poly.Count - 1];
            dir = Vector2.right;
        }

        private void ClearArrows()
        {
            foreach (var a in _arrows)
                if (a != null) { if (Application.isPlaying) Destroy(a.gameObject); else DestroyImmediate(a.gameObject); }
            _arrows.Clear();
            _arrowDistance.Clear();
            // also remove leftovers after a domain reload (references lost, objects not saved)
            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                var c = transform.GetChild(i);
                if ((c.gameObject.hideFlags & HideFlags.DontSave) == 0) continue;
                if (Application.isPlaying) Destroy(c.gameObject); else DestroyImmediate(c.gameObject);
            }
        }

        private void OnDisable() => ClearArrows();
    }
}
