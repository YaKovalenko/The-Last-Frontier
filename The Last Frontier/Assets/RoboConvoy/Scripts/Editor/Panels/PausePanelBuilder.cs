using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiAnimationSetup;
using static RoboConvoy.Editor.UiButtons;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class PausePanelBuilder
    {
        private static readonly Color Overlay = new Color(0.02f, 0.02f, 0.06f, 0.72f);
        private static readonly Color Accent = new Color(1f, 0.72f, 0.12f);
        private static readonly Color Glyph = new Color(1f, 0.78f, 0.2f);

        public static PauseView Build(RectTransform canvas)
        {
            var overlay = AddImage("PausePanel", canvas, Overlay, stretch: true);
            var panel = AddPic("Panel", overlay, "panel_main.png", 110, 380, 970, 1420);
            AddHeader(panel);
            var resume = AddLabeledButton("ResumeButton", overlay, "btn_big_yellow.png", 200, 690, 880, 910, "RESUME", 86, Cream,
                YellowOutline, "icon_play.png", Cream);
            var restart = AddSquareButton("RestartButton", overlay, 225, 975, 515, 1250, "icon_restart.png", "RESTART");
            var home = AddSquareButton("HomeButton", overlay, 565, 975, 855, 1250, "icon_home.png", "HOME");
            AddPopIn(overlay, panel, resume, restart, home);
            return CreateView(overlay, resume, restart, home);
        }

        private static void AddHeader(RectTransform panel)
        {
            var badge = AddPic("Badge", panel, "btn_hex.png", 420, 330, 660, 530);
            Rebase(badge, panel);
            AddIcon("Glyph", badge, "icon_pause.png", 490, 375, 590, 485, Glyph);
            AddRefText("Title", panel, "PAUSED", 104, Cream, 270, 545, 810, 670, Ink, 0.36f);
            foreach (var (x0, x1) in new[] { (150f, 300f), (780f, 930f) })
                AddRefText("Bars", panel, "=", 130, Accent, x0, 560, x1, 665, Ink, 0.2f).Tmp().fontStyle = FontStyles.Italic;
        }

        private static PauseView CreateView(RectTransform overlay, Button resume, Button restart, Button home)
        {
            var view = overlay.gameObject.AddComponent<PauseView>();
            SetRefs(view, ("resume", resume), ("restart", restart), ("home", home));
            overlay.gameObject.SetActive(false);
            return view;
        }
    }
}
