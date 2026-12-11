using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.UiFactory;

namespace RoboConvoy.Editor
{
    internal static class BannerBuilder
    {
        private static readonly Color Outline = new Color(0.42f, 0.1f, 0.03f);

        public static (RectTransform banner, TextMeshProUGUI text) Build(RectTransform canvas)
        {
            var banner = AddRect("Banner", canvas, stretch: true);
            banner.pivot = new Vector2(0.5f, 1f - 390f / RefHeight);
            AddArt("Ribbon", banner, "/UI/Wave2/banner_ribbon.png", 40, 300, 1040, 480).GetComponent<Image>().preserveAspect = false;
            var text = AddRefText("Text", banner, "DEFEND THE REACTOR!", 64, Color.white, 150, 335, 930, 435, Outline, 0.3f).Tmp();
            banner.gameObject.SetActive(false);
            return (banner, text);
        }
    }
}
