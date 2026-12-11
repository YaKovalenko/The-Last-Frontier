using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.UiButtons;
using static RoboConvoy.Editor.UiFactory;
using static RoboConvoy.Editor.UiLayout;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class HudBuilder
    {
        private const int WaveDots = 6;

        public static HudView Build(RectTransform canvas)
        {
            var hud = AddRect("Hud", canvas, stretch: true);
            var view = hud.gameObject.AddComponent<HudView>();
            AddButtons(hud, view);
            AddArt("TopBar", hud, HudArt + "hud_topbar.png", 140, 14, 940, 146);
            AddWave(hud, view);
            AddCoins(hud, view);
            return view;
        }

        private static void AddButtons(RectTransform hud, HudView view)
        {
            var pause = AddPicButton("PauseButton", hud, "btn_pause.png", 14, 22, 134, 136);
            var settings = AddPicButton("SettingsButton", hud, "btn_settings.png", 946, 22, 1066, 136);
            SetRefs(view, ("pause", pause), ("settings", settings));
        }

        private static void AddWave(RectTransform hud, HudView view)
        {
            var label = AddRefText("WaveLabel", hud, "WAVE 1/3", 36, Cream, 182, 50, 396, 108, Ink, 0.28f).Tmp();
            var track = AddRect("WaveTrack", hud, stretch: false);
            PlaceRef(track, 400, 44, 744, 112);
            AddTrackLine(track);
            AddTrackLayout(track);
            var dotEmpty = LoadSprite(HudArt + "hud_wave_dot_empty.png");
            SetArray(view, "waveDots", AddDots(track, dotEmpty));
            SetRefs(view, ("waveLabel", label), ("dotDone", LoadSprite(HudArt + "hud_wave_dot_done.png")), ("dotEmpty", dotEmpty),
                ("waveSkull", AddSkull(track)));
        }

        private static void AddTrackLine(RectTransform track)
        {
            var line = AddImage("Line", track, new Color(0.05f, 0.06f, 0.1f, 0.9f), stretch: false);
            line.anchorMin = new Vector2(0.04f, 0.46f);
            line.anchorMax = new Vector2(0.9f, 0.54f);
            line.offsetMin = line.offsetMax = Vector2.zero;
            line.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        }

        private static void AddTrackLayout(RectTransform track)
        {
            var layout = track.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 22f;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        }

        private static Image[] AddDots(RectTransform track, Sprite sprite)
        {
            var dots = new Image[WaveDots];
            for (var i = 0; i < dots.Length; i++) dots[i] = AddSized($"Dot{i}", track, sprite, new Vector2(34, 34));
            return dots;
        }

        private static GameObject AddSkull(RectTransform track)
        {
            var skull = AddSized("Skull", track, LoadSprite(HudArt + "hud_wave_skull.png"), new Vector2(100, 66));
            skull.preserveAspect = true;
            return skull.gameObject;
        }

        private static Image AddSized(string name, RectTransform parent, Sprite sprite, Vector2 size)
        {
            var rt = AddRect(name, parent, stretch: false);
            rt.sizeDelta = size;
            return StaticImage(rt, sprite);
        }

        private static void AddCoins(RectTransform hud, HudView view)
        {
            AddArt("Coin", hud, HudArt + "icon_coin.png", 752, 48, 812, 108);
            var coins = AddRefText("CoinsLabel", hud, "100", 34, Cream, 818, 46, 914, 110, Ink, 0.3f).Tmp();
            coins.alignment = TextAlignmentOptions.Left;
            SetRefs(view, ("coinsLabel", coins));
        }

    }
}
