using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;

namespace RoboConvoy.Editor
{
    internal static class WorldLayout
    {
        public const float RoadWidthPx = 150f;
        public const int OrderGround = 0, OrderRoad = 1, OrderReactor = 5, OrderShadow = 500, OrderProjectile = 1900;
        public const int OrderAim = 1950, OrderTurret = 2000, OrderVfx = 2600, OrderMarker = 3000;

        public static Vector2 RefToWorld(float px, float py) =>
            new Vector2((px - RefWidth * 0.5f) / PixelsPerUnit, (RefHeight * 0.5f - py) / PixelsPerUnit);

        public static GameObject NewChild(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        public static Transform WorldSprite(string name, Transform parent, string artPath, Vector2 pos, float widthPx, int order)
        {
            var sr = NewSprite(name, parent, artPath, pos, order);
            if (sr.sprite != null) sr.transform.localScale = Vector3.one * (widthPx / PixelsPerUnit / sr.sprite.bounds.size.x);
            return sr.transform;
        }

        public static Transform ScaledSprite(string name, Transform parent, string artPath, Vector2 pos, float scale, int order)
        {
            var sr = NewSprite(name, parent, artPath, pos, order);
            sr.transform.localScale = Vector3.one * scale;
            return sr.transform;
        }

        public static void FitWidth(Transform t, Sprite sprite, float widthPx)
        {
            if (sprite != null) t.localScale = Vector3.one * (widthPx / PixelsPerUnit / sprite.bounds.size.x);
        }

        private static SpriteRenderer NewSprite(string name, Transform parent, string artPath, Vector2 pos, int order)
        {
            var go = NewChild(name, parent);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite(artPath);
            sr.sortingOrder = order;
            if (sr.sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {ArtDir}{artPath}");
            return sr;
        }
    }
}
