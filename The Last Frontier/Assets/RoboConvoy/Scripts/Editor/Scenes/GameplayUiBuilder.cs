using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;

namespace RoboConvoy.Editor
{
    internal static class GameplayUiBuilder
    {
        public static GameplayUi Build(RectTransform canvas)
        {
            var ui = new GameplayUi { Vignette = AddVignette(canvas), Hud = HudBuilder.Build(canvas), Cards = UpgradeBarBuilder.Build(canvas) };
            PinChildren((RectTransform)ui.Hud.transform, top: true);
            PinChildren((RectTransform)ui.Cards[0].transform.parent, top: false);
            (ui.Banner, ui.BannerText) = BannerBuilder.Build(canvas);
            FtueBuilder.Build(canvas);
            ui.Pause = PausePanelBuilder.Build(canvas);
            ui.Result = ResultPanelBuilder.Build(canvas);
            ui.Settings = SettingsPanelBuilder.Build(canvas);
            return ui;
        }

        private static Image AddVignette(RectTransform canvas)
        {
            var vignette = AddImage("DangerVignette", canvas, new Color(1f, 0f, 0f, 0f), stretch: true).GetComponent<Image>();
            vignette.sprite = LoadSprite("/UI/Wave2/danger_vignette.png") ?? GeneratedSprite("vignette");
            vignette.raycastTarget = false;
            return vignette;
        }
    }
}
