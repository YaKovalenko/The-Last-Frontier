using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class TurretBuilder
    {
        private static readonly Color BeamColor = new Color(0.3f, 0.85f, 1f, 0.9f);

        public static (Transform pivot, TurretView view) Create(Transform root)
        {
            var pivot = NewChild("TurretPivot", root).transform;
            pivot.localPosition = RefToWorld(473, 1372);
            WorldSprite("Base", pivot, "/Turret/base_gen.png", new Vector2(0f, -40f / PixelsPerUnit), 330, OrderTurret);
            var head = WorldSprite("Head", pivot, "/Turret/Head/Head_08.png", Vector2.zero, 230, OrderTurret + 1);
            var headView = head.gameObject.AddComponent<DirectionalSpriteView>();
            SetRefs(headView, ("set", SpriteSetBuilder.GetOrCreate("Head", ArtDir + "/Turret/Head")), ("target", head.GetComponent<SpriteRenderer>()));
            return (pivot, CreateView(pivot, head, headView));
        }

        private static TurretView CreateView(Transform pivot, Transform head, DirectionalSpriteView headView)
        {
            var go = NewChild("TurretView", pivot.parent);
            go.transform.position = pivot.position;
            var line = AddAimLine(go);
            var cross = ScaledSprite("Crosshair", go.transform, "/UI/Markers/crosshair.png", Vector2.zero, 1.6f, OrderAim + 1);
            var view = go.AddComponent<TurretView>();
            SetRefs(view, ("aimLine", line), ("crosshair", cross), ("head", headView), ("recoilTarget", head));
            SetFloat(view, "muzzleDistance", 0.95f);
            return view;
        }

        private static LineRenderer AddAimLine(GameObject go)
        {
            var line = go.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.widthMultiplier = 0.07f;
            line.sharedMaterial = SpriteMaterial;
            line.startColor = BeamColor;
            line.endColor = new Color(BeamColor.r, BeamColor.g, BeamColor.b, 0f);
            line.sortingOrder = OrderAim;
            return line;
        }
    }
}
