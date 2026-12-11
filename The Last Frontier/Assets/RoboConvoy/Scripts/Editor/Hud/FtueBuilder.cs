using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiFactory;

namespace RoboConvoy.Editor
{
    internal static class FtueBuilder
    {
        private static readonly Color DimColor = new Color(0.02f, 0.03f, 0.08f, 0.5f);
        private static readonly Color RingColor = new Color(1f, 0.85f, 0.25f, 0.95f);
        private static readonly Color TipFallback = new Color(0.08f, 0.11f, 0.22f, 0.92f);
        private static readonly Color TipOutline = new Color(0.05f, 0.07f, 0.16f);

        public static FtueDirector Build(RectTransform canvas)
        {
            var root = AddRect("Ftue", canvas, stretch: true);
            var group = AddPassiveGroup(root);
            var dim = AddDim(root);
            var ring = AddRing(root);
            var tip = AddTip(root);
            var hand = AddPointer("Hand", root, Derived(DerivedArt.Hand), new Vector2(200f, 250f));
            var arrow = AddPointer("Arrow", root, LoadSprite("/UI/Wave3/ftue_arrow.png"), new Vector2(150f, 150f));
            root.gameObject.SetActive(false);
            ScenePrefabs.Save(root);
            return CreateDirector(canvas, group, dim, ring, tip, hand, arrow);
        }

        private static Image AddDim(RectTransform root)
        {
            var dim = AddImage("Dim", root, DimColor, stretch: true).GetComponent<Image>();
            dim.raycastTarget = false;
            return dim;
        }

        private static CanvasGroup AddPassiveGroup(RectTransform root)
        {
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            return group;
        }

        private static RectTransform AddRing(RectTransform root)
        {
            var ring = AddRect("FocusRing", root, stretch: false);
            ring.sizeDelta = new Vector2(240f, 240f);
            StaticImage(ring, LoadSprite("/UI/Wave3/ftue_focus_ring.png") ?? GeneratedSprite("ring")).color = RingColor;
            return ring;
        }

        private static (RectTransform rt, Image icon, TextMeshProUGUI text) AddTip(RectTransform root)
        {
            var tip = AddRect("Tip", root, stretch: false);
            tip.sizeDelta = new Vector2(820f, 200f);
            StyleTip(tip.gameObject.AddComponent<Image>());
            var icon = AddTipIcon(tip);
            var text = AddTipText(tip);
            return (tip, icon, text);
        }

        private static void StyleTip(Image image)
        {
            var art = Derived(DerivedArt.TooltipPanel);
            image.sprite = art;
            image.type = art != null ? Image.Type.Sliced : Image.Type.Simple;
            image.color = art != null ? Color.white : TipFallback;
            image.raycastTarget = false;
        }

        private static Image AddTipIcon(RectTransform tip)
        {
            var rt = AddRect("Icon", tip, stretch: false);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(120f, 120f);
            rt.anchoredPosition = new Vector2(95f, 0f);
            var image = StaticImage(rt, null);
            image.preserveAspect = true;
            return image;
        }

        private static TextMeshProUGUI AddTipText(RectTransform tip)
        {
            var rt = AddText("Text", tip, "", 50, Color.white);
            Stretch(rt);
            rt.offsetMin = new Vector2(170f, 22f);
            rt.offsetMax = new Vector2(-36f, -22f);
            var tmp = rt.Tmp();
            tmp.enableAutoSizing = true;
            (tmp.fontSizeMin, tmp.fontSizeMax) = (30, 50);
            FontKit.Apply(tmp, TipOutline, 0.22f);
            return tmp;
        }

        private static Sprite Derived(string name) => UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(DerivedArt.PathOf(name));

        private static Image AddPointer(string name, RectTransform root, Sprite art, Vector2 size)
        {
            var rt = AddRect(name, root, stretch: false);
            rt.sizeDelta = size;
            var image = StaticImage(rt, art);
            image.preserveAspect = true;
            return image;
        }

        private static FtueDirector CreateDirector(RectTransform canvas, CanvasGroup group, Image dim, RectTransform ring,
            (RectTransform rt, Image icon, TextMeshProUGUI text) tip, Image hand, Image arrow)
        {
            hand.rectTransform.pivot = new Vector2(0.3f, 0.95f);
            arrow.gameObject.SetActive(false);
            var director = new GameObject("FtueDirector").AddComponent<FtueDirector>();
            director.transform.SetParent(canvas, false);
            SetRefs(director, ("canvas", canvas), ("root", group), ("dim", dim), ("hand", hand.rectTransform), ("tip", tip.rt),
                ("tipText", tip.text), ("focusRing", ring), ("arrow", arrow.rectTransform), ("handImage", hand), ("icon", tip.icon));
            SetRefs(director, ("handUp", Derived(DerivedArt.Hand)), ("handDown", Derived(DerivedArt.HandPressed)));
            SetArray(director, "icons", LoadSprite("/UI/Wave3/ftue_icon_reactor.png"), LoadSprite("/UI/Wave3/ftue_icon_hold.png"), LoadSprite("/UI/Wave3/ftue_icon_weak.png"));
            return director;
        }
    }
}
