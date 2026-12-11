using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class HealthBarBuilder
    {
        private const float Width = 1.05f, Height = 0.15f, Border = 0.035f;
        private static readonly Color BackColor = new Color(0.07f, 0.1f, 0.18f, 0.9f);
        private static readonly Color FallbackFill = new Color(1f, 0.32f, 0.22f);

        public static (GameObject root, Transform fill) Build(Transform parent)
        {
            var root = NewChild("HealthBar", parent);
            root.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            Bar("Back", root.transform, Vector2.zero, new Vector2(Width, Height) * 0.92f, BackColor, OrderMarker - 3, null);
            AddFrame(root.transform);
            var fill = AddFill(root.transform);
            root.SetActive(false);
            return (root, fill);
        }

        private static void AddFrame(Transform root)
        {
            var frame = LoadSprite("/UI/Wave2/hp_bar_frame.png");
            if (frame == null) return;
            Bar("Frame", root, Vector2.zero, new Vector2(Width + Border * 2f, Height + Border * 2f), Color.white, OrderMarker - 1, frame);
        }

        private static Transform AddFill(Transform root)
        {
            var pivot = NewChild("Fill", root).transform;
            pivot.localPosition = new Vector3(-Width * 0.5f, 0f, 0f);
            var art = LoadSprite("/UI/Wave2/hp_bar_fill.png");
            Bar("Bar", pivot, new Vector2(Width * 0.5f, 0f), new Vector2(Width, Height), art != null ? Color.white : FallbackFill, OrderMarker - 2, art);
            return pivot;
        }

        private static void Bar(string name, Transform parent, Vector2 pos, Vector2 size, Color color, int order, Sprite art)
        {
            var sprite = art != null ? art : GeneratedSprite("white");
            var spriteSize = sprite != null ? (Vector2)sprite.bounds.size : Vector2.one;
            var go = NewChild(name, parent);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(size.x / spriteSize.x, size.y / spriteSize.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
        }
    }
}
