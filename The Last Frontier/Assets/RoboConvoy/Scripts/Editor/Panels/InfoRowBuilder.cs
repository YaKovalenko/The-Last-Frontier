using TMPro;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class InfoRowBuilder
    {
        private static readonly Color DividerColor = new Color(1f, 1f, 1f, 0.18f);

        public static TextMeshProUGUI Build(Transform parent, string name, float y0, string text, string icon, string fallback)
        {
            var row = AddPic(name, parent, "panel_row.png", 170, y0, 910, y0 + 125);
            var sprite = LoadSprite(KitArt + icon) ?? (fallback != null ? LoadSprite(fallback) : null);
            if (sprite != null) AddIconCell(row, sprite, y0);
            var label = AddRefText("Text", row, text, 52, Cream, 385, y0 + 27, 880, y0 + 98, Ink, 0.32f).Tmp();
            label.alignment = TextAlignmentOptions.Left;
            return label;
        }

        private static void AddIconCell(RectTransform row, Sprite sprite, float y0)
        {
            var icon = AddRect("Icon", row, stretch: false);
            PlaceRef(icon, 215, y0 + 22, 325, y0 + 103);
            Rebase(icon, row);
            StaticImage(icon, sprite).preserveAspect = true;
            var divider = AddImage("Divider", row, DividerColor, stretch: false);
            PlaceRef(divider, 355, y0 + 22, 359, y0 + 103);
            Rebase(divider, row);
        }
    }
}
