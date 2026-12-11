using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiAnimationSetup;
using static RoboConvoy.Editor.UiButtons;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class ResultPanelBuilder
    {
        private const string WreckArt = "/VFX/Wave2/wreck_standard.png";

        public static ResultView Build(RectTransform canvas)
        {
            var root = AddRect("ResultPanel", canvas, stretch: true);
            var view = root.gameObject.AddComponent<ResultView>();
            var victory = BuildVictory(root, view);
            var defeat = BuildDefeat(root, view);
            SetRefs(view, ("victoryRoot", victory.root), ("defeatRoot", defeat.root));
            SetArray(view, "replayButtons", victory.replay, defeat.replay);
            SetArray(view, "homeButtons", victory.home, defeat.home);
            root.gameObject.SetActive(false);
            return view;
        }

        private static (GameObject root, Button replay, Button home) BuildVictory(RectTransform root, ResultView view)
        {
            var screen = AddScreen("Victory", root, "bg_victory.png");
            var panel = AddPic("Panel", screen, "panel_main.png", 63, 350, 1017, 1720);
            AddVictoryHeader(screen);
            AddVictoryRows(screen, view);
            var next = AddNextButton(screen, view);
            var restart = AddSquareButton("RestartButton", screen, 225, 1335, 515, 1595, "icon_restart.png", "RESTART");
            var home = AddSquareButton("HomeButton", screen, 565, 1335, 855, 1595, "icon_home.png", "HOME");
            AddPopIn(screen, panel, next, restart, home);
            return (screen.gameObject, restart, home);
        }

        private static void AddVictoryHeader(RectTransform screen)
        {
            AddPic("Trophy", screen, "emblem_trophy.png", 290, 120, 790, 420);
            AddPic("Ribbon", screen, "ribbon_victory.png", 150, 440, 930, 640);
            AddRefText("Title", screen, "VICTORY!", 96, Color.white, 300, 482, 780, 580, GoldOutline, 0.32f);
        }

        private static void AddVictoryRows(RectTransform screen, ResultView view)
        {
            InfoRowBuilder.Build(screen, "ReactorRow", 655, "Reactor secured", "icon_reactor.png", "/Reactor/active.png");
            var info = InfoRowBuilder.Build(screen, "DestroyedRow", 793, "Destroyed 8/8", "icon_destroyed.png", WreckArt);
            var time = InfoRowBuilder.Build(screen, "TimeRow", 931, "Time 0:41", "icon_timer.png", null);
            SetRefs(view, ("victoryInfo", info), ("victoryTime", time));
        }

        private static Button AddNextButton(RectTransform screen, ResultView view)
        {
            var next = AddLabeledButton("NextButton", screen, "btn_big_yellow.png", 175, 1060, 905, 1300, "NEXT", 100, Cream, YellowOutline);
            AddPulse(next.transform, 0.03f);
            SetRefs(view, ("next", next));
            return next;
        }

        private static (GameObject root, Button replay, Button home) BuildDefeat(RectTransform root, ResultView view)
        {
            var screen = AddScreen("Defeat", root, "bg_defeat.png");
            var panel = AddPic("Panel", screen, "panel_main.png", 46, 290, 1034, 1750);
            AddDefeatHeader(screen);
            var info = AddDefeatRows(screen);
            var retry = AddRetryButton(screen);
            var home = AddSquareButton("HomeButton", screen, 235, 1430, 505, 1640, "icon_home.png", "HOME");
            var settings = AddSquareButton("SettingsButton", screen, 575, 1430, 845, 1640, "icon_settings.png", "SETTINGS");
            AddPopIn(screen, panel, retry, home, settings);
            SetRefs(view, ("defeatInfo", info), ("settings", settings));
            return (screen.gameObject, retry, home);
        }

        private static Button AddRetryButton(RectTransform screen) =>
            AddLabeledButton("RetryButton", screen, "btn_big_red.png", 195, 1215, 885, 1400, "RETRY", 84, Color.white,
                RedOutline, "icon_restart.png", Cream);

        private static void AddDefeatHeader(RectTransform screen)
        {
            AddPic("Scene", screen, "defeat_scene.png", 125, 600, 955, 905);
            AddPic("Emblem", screen, "emblem_skull_shield.png", 250, 40, 830, 340);
            AddPic("Ribbon", screen, "ribbon_defeat.png", 125, 390, 955, 590);
            AddRefText("Title", screen, "DEFEAT", 96, Color.white, 300, 432, 780, 530, RedOutline, 0.32f);
        }

        private static TextMeshProUGUI AddDefeatRows(RectTransform screen)
        {
            InfoRowBuilder.Build(screen, "ReactorRow", 935, "Reactor breached", "icon_breach.png", "/Reactor/critical.png");
            return InfoRowBuilder.Build(screen, "DestroyedRow", 1070, "Destroyed 0/8", "icon_destroyed.png", WreckArt);
        }
    }
}
