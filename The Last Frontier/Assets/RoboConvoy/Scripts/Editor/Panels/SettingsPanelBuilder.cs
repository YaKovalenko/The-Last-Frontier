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
    internal static class SettingsPanelBuilder
    {
        public static SettingsPanelView Build(RectTransform parent)
        {
            var screen = AddScreen("SettingsPanel", parent, "bg_menu.png", 0.25f);
            var panel = AddPic("Panel", screen, "panel_main.png", 52, 333, 1028, 1540);
            AddHeader(screen);
            var view = screen.gameObject.AddComponent<SettingsPanelView>();
            AddToggleRows(screen, view);
            SetRefs(view, ("masterVolume", AddVolumeRow(screen)), ("back", AddBackButton(screen, panel)));
            screen.gameObject.SetActive(false);
            return view;
        }

        private static void AddHeader(RectTransform screen)
        {
            var badge = AddPic("Badge", screen, "btn_hex.png", 418, 262, 662, 472);
            AddIcon("Gear", badge, "icon_settings.png", 480, 302, 600, 427, Cream);
            AddRefText("Title", screen, "SETTINGS", 92, Cream, 250, 492, 830, 598, Ink, 0.36f);
        }

        private static void AddToggleRows(RectTransform screen, SettingsPanelView view)
        {
            var sfx = AddToggleRow(screen, "Sfx", "SOUND", "icon_sound.png", 630, 770);
            var music = AddToggleRow(screen, "Music", "MUSIC", "icon_music.png", 800, 940);
            var haptics = AddToggleRow(screen, "Vibration", "VIBRATION", "icon_vibration.png", 970, 1110);
            SetRefs(view, ("music", music), ("sfx", sfx), ("haptics", haptics));
        }

        private static Toggle AddToggleRow(RectTransform screen, string id, string label, string icon, float y0, float y1)
        {
            var row = AddPic(id + "Row", screen, "panel_row.png", 160, y0, 920, y1);
            var cy = (y0 + y1) * 0.5f;
            AddIcon("Icon", row, icon, 200, cy - 46, 292, cy + 46, Cream);
            AddRefText("Label", row, label, 54, Cream, 335, cy - 38, 660, cy + 36, Ink, 0.3f).Tmp().alignment = TextAlignmentOptions.Left;
            return AddKitToggle(id + "Toggle", screen, 690, cy - 50, 880, cy + 50);
        }

        private static Slider AddVolumeRow(RectTransform screen)
        {
            var row = AddPic("VolumeRow", screen, "panel_row.png", 160, 1140, 920, 1345);
            AddIcon("VolumeIcon", row, "icon_volume.png", 200, 1196, 292, 1288, Cream);
            AddRefText("VolumeLabel", screen, "VOLUME", 50, Cream, 330, 1165, 620, 1220, Ink, 0.25f).Tmp().alignment = TextAlignmentOptions.Left;
            return VolumeSliderBuilder.Build(screen);
        }

        private static Button AddBackButton(RectTransform screen, RectTransform panel)
        {
            var back = AddLabeledButton("BackButton", screen, "btn_big_yellow.png", 270, 1395, 810, 1595, "BACK", 78, Cream,
                YellowOutline, "icon_left.png", Cream);
            AddPopIn(screen, panel, back);
            return back;
        }
    }
}
