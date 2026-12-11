using TMPro;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class FloatingNumberPrefabBuilder
    {
        public static FloatingText Build()
        {
            var go = new GameObject("FloatingNumber");
            var tmp = go.AddComponent<TextMeshPro>();
            Style(tmp);
            SetRefs(go.AddComponent<FloatingText>(), ("text", tmp));
            go.SetActive(false);
            return SavePrefab<FloatingText>(go, PrefabsDir + "/FloatingNumber.prefab");
        }

        private static void Style(TextMeshPro tmp)
        {
            tmp.font = FontKit.Font;
            var mat = FontKit.Style(new Color(0.1f, 0.05f, 0.03f), 0.28f);
            if (mat != null) tmp.fontSharedMaterial = mat;
            tmp.fontSize = 5.5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(4f, 1.5f);
            tmp.sortingOrder = OrderVfx + 50;
            tmp.text = "20";
        }
    }
}
