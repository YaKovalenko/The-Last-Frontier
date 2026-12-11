using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.UiLayout;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class UiFactory
    {
        public static TextMeshProUGUI Tmp(this RectTransform rt) => rt.GetComponent<TextMeshProUGUI>();

        public static RectTransform AddRect(string name, Transform parent, bool stretch)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            if (stretch) Stretch(rt);
            return rt;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static RectTransform AddImage(string name, Transform parent, Color color, bool stretch)
        {
            var rt = AddRect(name, parent, stretch);
            rt.gameObject.AddComponent<Image>().color = color;
            return rt;
        }

        public static Image StaticImage(RectTransform rt, Sprite sprite)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        public static RectTransform AddText(string name, Transform parent, string text, float size, Color color)
        {
            var rt = AddRect(name, parent, stretch: false);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            FontKit.Apply(tmp, new Color(0.06f, 0.1f, 0.2f), 0.2f);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return rt;
        }

        public static RectTransform AddRefText(string name, Transform parent, string text, float size, Color color,
            float x0, float y0, float x1, float y1, Color outline, float outlineWidth = 0.2f)
        {
            var rt = AddText(name, parent, text, size, color);
            PlaceRef(rt, x0, y0, x1, y1);
            RebaseIfNested(rt, parent);
            var tmp = rt.Tmp();
            FontKit.Apply(tmp, outline, outlineWidth);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.enableAutoSizing = true;
            (tmp.fontSizeMin, tmp.fontSizeMax) = (size * 0.5f, size);
            return rt;
        }

        public static RectTransform AddPic(string name, Transform parent, string art, float x0, float y0, float x1, float y1)
        {
            var rt = AddRect(name, parent, stretch: false);
            PlaceRef(rt, x0, y0, x1, y1);
            var img = StaticImage(rt, Kit(art));
            if (img.sprite != null && img.sprite.border != Vector4.zero) SliceToWidth(img, x1 - x0);
            else img.preserveAspect = true;
            return rt;
        }

        public static RectTransform AddArt(string name, Transform parent, string artPath, float x0, float y0, float x1, float y1)
        {
            var rt = AddRect(name, parent, stretch: false);
            PlaceRef(rt, x0, y0, x1, y1);
            RebaseIfNested(rt, parent);
            var img = StaticImage(rt, LoadSprite(artPath));
            img.preserveAspect = true;
            if (img.sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {artPath}");
            return rt;
        }

        public static RectTransform AddIcon(string name, RectTransform parent, string icon, float x0, float y0, float x1, float y1, Color tint)
        {
            var rt = AddPic(name, parent, icon, x0, y0, x1, y1);
            Rebase(rt, parent);
            rt.GetComponent<Image>().color = tint;
            AddIconEffects(rt.gameObject);
            return rt;
        }

        public static RectTransform AddScreen(string name, Transform parent, string background, float dim = 0f)
        {
            var root = AddRect(name, parent, stretch: true);
            AddBackFill(root, background);
            if (dim > 0f) AddImage("Dim", root, new Color(0.04f, 0.04f, 0.1f, dim), stretch: true);
            return root;
        }

        public static void SetKitSliced(Image img, string art, float width)
        {
            img.sprite = Kit(art);
            img.raycastTarget = false;
            if (img.sprite != null && img.sprite.border != Vector4.zero) SliceToWidth(img, width);
        }

        public static void MakeHorizontalFill(Image img)
        {
            img.preserveAspect = false;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = 0;
            img.fillAmount = 1f;
        }

        private static void SliceToWidth(Image img, float width)
        {
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = CanvasPpu / (img.sprite.pixelsPerUnit * width / img.sprite.rect.width);
        }

        private static void AddBackFill(RectTransform root, string background)
        {
            var fill = AddRect("BackFill", root, stretch: false);
            Place(fill, new Vector2(0.5f, 0.5f), new Vector2(RefWidth, RefHeight));
            fill.gameObject.AddComponent<Image>().sprite = Kit(background);
            var fitter = fill.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = RefWidth / RefHeight;
        }

        private static void AddIconEffects(GameObject go)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(Ink.r, Ink.g, Ink.b, 0.9f);
            outline.effectDistance = new Vector2(4f, -4f);
            var drop = go.AddComponent<Shadow>();
            drop.effectColor = new Color(0f, 0f, 0f, 0.45f);
            drop.effectDistance = new Vector2(0f, -7f);
        }
    }
}
