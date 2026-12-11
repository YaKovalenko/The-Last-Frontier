using UnityEngine;
using static RoboConvoy.Editor.ReferenceScreen;

namespace RoboConvoy.Editor
{
    internal static class UiLayout
    {
        public static void PlaceRef(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(x1 - x0, y1 - y0);
            rt.anchoredPosition = new Vector2((x0 + x1) * 0.5f - RefWidth * 0.5f, RefHeight * 0.5f - (y0 + y1) * 0.5f);
        }

        public static void Place(Transform t, Vector2 anchor, Vector2 size)
        {
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }

        public static void Rebase(RectTransform child, RectTransform parent)
        {
            for (var p = parent; p != null && IsPoint(p); p = p.parent as RectTransform)
                child.anchoredPosition -= p.anchoredPosition;
        }

        public static void RebaseIfNested(RectTransform child, Transform parent)
        {
            if (parent is RectTransform prt && IsPoint(prt)) Rebase(child, prt);
        }

        public static void PinChildren(RectTransform root, bool top)
        {
            root.gameObject.AddComponent<SafeAreaFitter>();
            foreach (Transform c in root) PinChild((RectTransform)c, top ? 1f : 0f);
        }

        public static void PinGroup(RectTransform root, string name, bool top, params Component[] items)
        {
            var group = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            group.SetParent(root, false);
            (group.anchorMin, group.anchorMax, group.offsetMin, group.offsetMax) = (Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            foreach (var item in items) item.transform.SetParent(group, false);
            PinChildren(group, top);
        }

        private static void PinChild(RectTransform rt, float y)
        {
            if (!IsPoint(rt)) return;
            var p = rt.anchoredPosition;
            p.y += RefHeight * (rt.anchorMin.y - y);
            rt.anchorMin = rt.anchorMax = new Vector2(rt.anchorMin.x, y);
            rt.anchoredPosition = p;
        }

        private static bool IsPoint(RectTransform rt) => rt.anchorMin == rt.anchorMax;
    }
}
