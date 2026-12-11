using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.SceneScaffold;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiAnimationSetup;
using static RoboConvoy.Editor.UiButtons;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class MainMenuSceneBuilder
    {
        private static readonly Color GradientTop = new Color(1f, 0.96f, 0.45f);
        private static readonly Color GradientBottom = new Color(0.98f, 0.4f, 0.02f);

        public static string Build()
        {
            var scene = NewEmptyScene();
            new GameObject("Music").AddComponent<MusicCue>();
            CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas();
            var menuView = ScenePrefabs.Save(BuildMenu(canvas));
            var settingsView = ScenePrefabs.Save(SettingsPanelBuilder.Build(canvas));
            var installer = AddSceneContext<MainMenuInstaller>();
            SetRefs(installer, ("mainMenuView", menuView), ("settingsPanelView", settingsView), ("levelCatalog", LevelCatalogBuilder.GetOrCreate()));
            return Save(scene, SceneNames.MainMenu);
        }

        private static MainMenuView BuildMenu(RectTransform canvas)
        {
            var root = AddScreen("MainMenu", canvas, "bg_menu.png");
            var titlePlate = AddTitle(root);
            var settings = AddPicButton("SettingsButton", root, "btn_settings.png", 944, 24, 1064, 144);
            var play = AddPlayButton(root);
            var view = root.gameObject.AddComponent<MainMenuView>();
            var (selector, prev, next) = AddLevelSelector(root, view);
            PinGroup(root, "Top", true, titlePlate, settings);
            PinGroup(root, "Bottom", false, play, selector, prev, next);
            AddPopIn(root, titlePlate, play, selector, settings);
            SetRefs(view, ("play", play), ("settings", settings), ("root", root.gameObject));
            return view;
        }

        private static Button AddPlayButton(RectTransform root)
        {
            var play = AddLabeledButton("PlayButton", root, "btn_big_yellow.png", 110, 1120, 970, 1430, null, 0, Cream, Ink, "icon_play.png", IconOnYellow);
            AddPulse(play.transform, 0.035f);
            return play;
        }

        private static RectTransform AddTitle(RectTransform root)
        {
            var plate = AddPic("TitlePlate", root, "panel_level_select.png", 95, 175, 985, 545);
            AddRefText("TitleTop", plate, "THE LAST", 124, Cream, 170, 225, 910, 355, Ink, 0.36f).Tmp().characterSpacing = 8f;
            StyleFrontier(AddRefText("TitleBottom", plate, "FRONTIER", 200, Color.white, 125, 335, 955, 510, Ink, 0.36f).Tmp());
            return plate;
        }

        private static void StyleFrontier(TextMeshProUGUI text)
        {
            text.characterSpacing = 8f;
            text.enableVertexGradient = true;
            text.colorGradient = new VertexGradient(GradientTop, GradientTop, GradientBottom, GradientBottom);
        }

        private static (RectTransform, Button, Button) AddLevelSelector(RectTransform root, MainMenuView view)
        {
            var selector = AddPic("LevelSelect", root, "panel_level_select.png", 75, 1470, 1005, 1745);
            var label = AddRefText("LevelLabel", selector, "LEVEL 1\n<size=50%>DESERT OUTPOST</size>", 90, Cream, 300, 1522, 780, 1700, Ink, 0.32f).Tmp();
            label.lineSpacing = -10f;
            var prev = AddArrowButton("PrevLevel", root, 120, 300, flip: true);
            var next = AddArrowButton("NextLevel", root, 780, 960, flip: false);
            SetRefs(view, ("prevLevel", prev), ("nextLevel", next), ("levelLabel", label));
            return (selector, prev, next);
        }

        private static Button AddArrowButton(string name, RectTransform root, float x0, float x1, bool flip)
        {
            var button = AddLabeledButton(name, root, "btn_square_blue.png", x0, 1520, x1, 1695, null, 0, Cream, Ink, "icon_play.png", Cream);
            if (flip) button.transform.Find("Icon").localRotation = Quaternion.Euler(0f, 0f, 180f);
            SetClickSound(button, "ui_level_switch");
            return button;
        }
    }
}
