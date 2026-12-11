using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy.Editor
{
    /// <summary>
    /// Screens assembled from the transparent UI kit (Art/UI/Wave4) at the positions of the approved mock-ups
    /// (ArtSource/Generated/Wave4, 1080x1920 space). Text is live TMP (Lilita One), never baked into art.
    /// </summary>
    public static partial class ProjectSetupTool
    {
        private const string KitArt = "/UI/Wave4/";
        private const float RefWidth = 1080f, RefHeight = 1920f, CanvasPpu = 100f;
        private static readonly Color Cream = new Color(1f, 0.953f, 0.875f);
        private static readonly Color Ink = new Color(0.106f, 0.133f, 0.212f);
        private static readonly Color IconOnYellow = new Color(0.36f, 0.2f, 0.05f);

        // ---------- layout helpers (reference pixel space, origin top-left) ----------

        /// <summary>Full-screen background: an exact 1080x1920 frame plus an envelope fill for other aspects.</summary>
        private static RectTransform AddScreen(string name, Transform parent, string background, float dim = 0f)
        {
            var root = AddRect(name, parent, stretch: true);
            var fill = AddRect("BackFill", root, stretch: false);
            Place(fill, new Vector2(0.5f, 0.5f), new Vector2(RefWidth, RefHeight));
            var fillImage = fill.gameObject.AddComponent<Image>();
            fillImage.sprite = Kit(background);
            var fitter = fill.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = RefWidth / RefHeight;
            if (dim > 0f) AddImage("Dim", root, new Color(0.04f, 0.04f, 0.1f, dim), stretch: true);
            return root;
        }

        /// <summary>Kit picture at a reference-space rectangle. Sliced pieces keep their corners at the width's scale.</summary>
        private static RectTransform AddPic(string name, Transform parent, string art, float x0, float y0, float x1, float y1)
        {
            var rt = AddRect(name, parent, stretch: false);
            PlaceRef(rt, x0, y0, x1, y1);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Kit(art);
            img.raycastTarget = false;
            if (img.sprite != null && img.sprite.border != Vector4.zero)
            {
                img.type = Image.Type.Sliced;
                var scale = (x1 - x0) / img.sprite.rect.width;
                img.pixelsPerUnitMultiplier = CanvasPpu / (img.sprite.pixelsPerUnit * scale);
            }
            else img.preserveAspect = true;
            return rt;
        }

        /// <summary>Button from a kit piece; uses the "_pressed" variant when the kit has one, and springs on press.</summary>
        private static Button AddPicButton(string name, Transform parent, string art, float x0, float y0, float x1, float y1)
        {
            var rt = AddPic(name, parent, art, x0, y0, x1, y1);
            var img = rt.GetComponent<Image>();
            img.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            var pressed = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + KitArt + art.Replace(".png", "_pressed.png"));
            if (pressed != null)
            {
                button.transition = Selectable.Transition.SpriteSwap;
                button.spriteState = new SpriteState { pressedSprite = pressed, highlightedSprite = null };
            }
            else
            {
                var colors = button.colors;
                colors.pressedColor = new Color(0.82f, 0.82f, 0.82f);
                colors.disabledColor = Color.white;
                button.colors = colors;
            }
            UiSound.Add(rt.gameObject, art.StartsWith("btn_play") ? "ui_play" : "ui_click");
            rt.gameObject.AddComponent<PressScale>();
            return button;
        }

        /// <summary>Glyph (icon_*) placed by absolute reference coordinates inside a kit parent.</summary>
        private static RectTransform AddIcon(string name, RectTransform parent, string icon, float x0, float y0, float x1, float y1, Color tint)
        {
            var rt = AddPic(name, parent, icon, x0, y0, x1, y1);
            Rebase(rt, parent);
            rt.GetComponent<Image>().color = tint;
            var outline = rt.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(Ink.r, Ink.g, Ink.b, 0.9f);
            outline.effectDistance = new Vector2(4f, -4f);
            var drop = rt.gameObject.AddComponent<Shadow>();
            drop.effectColor = new Color(0f, 0f, 0f, 0.45f);
            drop.effectDistance = new Vector2(0f, -7f);
            return rt;
        }

        private static RectTransform AddRefText(string name, Transform parent, string text, float size, Color color,
            float x0, float y0, float x1, float y1, Color outline, float outlineWidth = 0.2f)
        {
            var rt = AddText(name, parent, text, size, color);
            PlaceRef(rt, x0, y0, x1, y1);
            if (parent is RectTransform prt && prt.anchorMin == prt.anchorMax) Rebase(rt, prt);
            var tmp = rt.GetComponent<TextMeshProUGUI>();
            FontKit.Apply(tmp, outline, outlineWidth);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.enableAutoSizing = true; // never spill out of the mock-up rectangle
            tmp.fontSizeMax = size;
            tmp.fontSizeMin = size * 0.5f;
            return rt;
        }

        private static void PlaceRef(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(x1 - x0, y1 - y0);
            rt.anchoredPosition = new Vector2((x0 + x1) * 0.5f - RefWidth * 0.5f, RefHeight * 0.5f - (y0 + y1) * 0.5f);
        }

        /// <summary>A child placed in absolute reference coordinates under a parent that was itself placed by PlaceRef.</summary>
        private static void Rebase(RectTransform child, RectTransform parent)
        {
            for (var p = parent; p != null && p.anchorMin == p.anchorMax; p = p.parent as RectTransform)
                child.anchoredPosition -= p.anchoredPosition;
        }

        private static Sprite Kit(string art)
        {
            var path = ArtDir + KitArt + art;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {path}");
            return sprite;
        }

        /// <summary>Big kit button with an optional glyph and a label, laid out like the mock-ups.</summary>
        private static Button AddLabeledButton(string name, Transform parent, string art, float x0, float y0, float x1, float y1,
            string label, float textSize, Color textColor, Color outline, string icon = null, Color? iconTint = null)
        {
            var button = AddPicButton(name, parent, art, x0, y0, x1, y1);
            var rt = (RectTransform)button.transform;
            float w = x1 - x0, h = y1 - y0, cy = (y0 + y1) * 0.5f;
            if (string.IsNullOrEmpty(label))
            {
                if (icon != null) { var s = Mathf.Min(w, h) * 0.6f; AddIcon("Icon", rt, icon, (x0 + x1) * 0.5f - s * 0.5f, (y0 + y1) * 0.5f - s * 0.55f, (x0 + x1) * 0.5f + s * 0.5f, (y0 + y1) * 0.5f + s * 0.45f, iconTint ?? Cream); }
                return button;
            }
            if (icon == null)
            {
                AddRefText("Label", rt, label, textSize, textColor, x0 + w * 0.1f, cy - textSize * 0.62f, x1 - w * 0.1f, cy + textSize * 0.55f, outline, 0.32f);
                return button;
            }
            var iconSize = textSize * 1.3f;
            var labelWidth = label.Length * textSize * 0.56f;
            var left = (x0 + x1) * 0.5f - (iconSize + 24f + labelWidth) * 0.5f;
            AddIcon("Icon", rt, icon, left, cy - iconSize * 0.55f, left + iconSize, cy + iconSize * 0.45f, iconTint ?? Cream);
            AddRefText("Label", rt, label, textSize, textColor, left + iconSize + 24f, cy - textSize * 0.62f, left + iconSize + 24f + labelWidth, cy + textSize * 0.55f, outline, 0.32f);
            return button;
        }

        /// <summary>Square blue button: glyph on top, caption under it (Restart / Home / Settings in the mock-ups).</summary>
        private static Button AddSquareButton(string name, Transform parent, float x0, float y0, float x1, float y1, string icon, string caption)
        {
            var button = AddPicButton(name, parent, "btn_square_blue.png", x0, y0, x1, y1);
            var rt = (RectTransform)button.transform;
            float w = x1 - x0, h = y1 - y0;
            AddIcon("Icon", rt, icon, x0 + w * 0.3f, y0 + h * 0.14f, x1 - w * 0.3f, y0 + h * 0.58f, Cream);
            AddRefText("Label", rt, caption, 46, Color.white, x0 + w * 0.08f, y0 + h * 0.6f, x1 - w * 0.08f, y0 + h * 0.84f, Ink, 0.32f);
            return button;
        }

        // ---------- settings ----------

        private static SettingsPanelView CreateSettingsPanel(RectTransform parent)
        {
            var screen = AddScreen("SettingsPanel", parent, "bg_menu.png", 0.25f);
            var panel = AddPic("Panel", screen, "panel_main.png", 52, 333, 1028, 1540);
            var badge = AddPic("Badge", screen, "btn_hex.png", 418, 262, 662, 472);
            AddIcon("Gear", badge, "icon_settings.png", 480, 302, 600, 427, Cream);
            AddRefText("Title", screen, "SETTINGS", 92, Cream, 250, 492, 830, 598, Ink, 0.36f);

            Toggle Row(string id, string label, string icon, float y0, float y1)
            {
                var row = AddPic(id + "Row", screen, "panel_row.png", 160, y0, 920, y1);
                var cy = (y0 + y1) * 0.5f;
                AddIcon("Icon", row, icon, 200, cy - 46, 292, cy + 46, Cream); // same box for every row icon
                AddRefText("Label", row, label, 54, Cream, 335, cy - 38, 660, cy + 36, Ink, 0.3f)
                    .GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Left;
                return AddKitToggle(id + "Toggle", screen, 690, cy - 50, 880, cy + 50);
            }

            var sfx = Row("Sfx", "SOUND", "icon_sound.png", 630, 770);
            var music = Row("Music", "MUSIC", "icon_music.png", 800, 940);
            var haptics = Row("Vibration", "VIBRATION", "icon_vibration.png", 970, 1110);

            AddPic("VolumeRow", screen, "panel_row.png", 160, 1140, 920, 1345);
            AddIcon("VolumeIcon", (RectTransform)screen.Find("VolumeRow"), "icon_volume.png", 200, 1196, 292, 1288, Cream);
            AddRefText("VolumeLabel", screen, "VOLUME", 50, Cream, 330, 1165, 620, 1220, Ink, 0.25f)
                .GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Left;
            var slider = AddRect("MasterVolumeSlider", screen, stretch: false);
            PlaceRef(slider, 330, 1235, 880, 1295);
            var track = AddImage("Track", slider, Color.white, stretch: true);
            SetKitSliced(track.GetComponent<Image>(), "slider_track.png", 550f);
            var fillArea = AddRect("Fill Area", slider, stretch: true);
            fillArea.offsetMin = new Vector2(6, 6);
            fillArea.offsetMax = new Vector2(-6, -6);
            var fill = AddImage("Fill", fillArea, Color.white, stretch: true);
            // Filled (cropped), not resized: the Slider then sets fillAmount and the segmented texture never squashes
            var fillImg = fill.GetComponent<Image>();
            fillImg.sprite = Kit("slider_fill.png");
            fillImg.raycastTarget = false;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = 0;
            var handleArea = AddRect("Handle Slide Area", slider, stretch: true);
            handleArea.offsetMin = new Vector2(30, 0);
            handleArea.offsetMax = new Vector2(-30, 0);
            var handle = AddImage("Handle", handleArea, Color.white, stretch: false);
            handle.GetComponent<Image>().sprite = Kit("slider_knob.png");
            handle.GetComponent<Image>().preserveAspect = true;
            handle.sizeDelta = new Vector2(92, 92);
            var sliderComp = slider.gameObject.AddComponent<Slider>();
            UiSound.Add(slider.gameObject);
            sliderComp.fillRect = fill;
            sliderComp.handleRect = handle;
            sliderComp.targetGraphic = handle.GetComponent<Image>();
            sliderComp.minValue = 0f;
            sliderComp.maxValue = 1f;
            sliderComp.value = SettingsService.DefaultMasterVolume;

            var back = AddLabeledButton("BackButton", screen, "btn_big_yellow.png", 270, 1395, 810, 1595, "BACK", 78, Cream,
                new Color(0.6f, 0.33f, 0.04f), "icon_left.png", Cream);
            AddPopIn(screen, panel, back);

            var view = screen.gameObject.AddComponent<SettingsPanelView>();
            SetRefs(view, ("music", music), ("sfx", sfx), ("haptics", haptics), ("masterVolume", sliderComp), ("back", back));
            screen.gameObject.SetActive(false);
            return view;
        }

        private static void SetKitSliced(Image img, string art, float width)
        {
            img.sprite = Kit(art);
            img.raycastTarget = false;
            if (img.sprite == null || img.sprite.border == Vector4.zero) return;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = CanvasPpu / (img.sprite.pixelsPerUnit * width / img.sprite.rect.width);
        }

        private static Toggle AddKitToggle(string name, Transform parent, float x0, float y0, float x1, float y1)
        {
            var off = AddPic(name, parent, "toggle_off.png", x0, y0, x1, y1);
            var offImage = off.GetComponent<Image>();
            offImage.raycastTarget = true;
            var on = AddImage("On", off, Color.white, stretch: true);
            var onImage = on.GetComponent<Image>();
            onImage.sprite = Kit("toggle_on.png");
            onImage.preserveAspect = true;
            onImage.raycastTarget = false;
            var toggle = off.gameObject.AddComponent<Toggle>();
            UiSound.Add(off.gameObject);
            toggle.targetGraphic = offImage;
            toggle.graphic = onImage;
            toggle.toggleTransition = Toggle.ToggleTransition.None;
            toggle.isOn = true;
            off.gameObject.AddComponent<PressScale>();
            return toggle;
        }

        // ---------- pause ----------

        private static PauseView CreatePausePanel(RectTransform canvas)
        {
            var overlay = AddImage("PausePanel", canvas, new Color(0.02f, 0.02f, 0.06f, 0.72f), stretch: true); // blocks gameplay input, darkens the field like the mock-up
            var panel = AddPic("Panel", overlay, "panel_main.png", 110, 380, 970, 1420);
            var badge = AddPic("Badge", panel, "btn_hex.png", 420, 330, 660, 530);
            Rebase(badge, panel);
            AddIcon("Glyph", badge, "icon_pause.png", 490, 375, 590, 485, new Color(1f, 0.78f, 0.2f));
            AddRefText("Title", panel, "PAUSED", 104, Cream, 270, 545, 810, 670, Ink, 0.36f);
            foreach (var (bx0, bx1) in new[] { (150f, 300f), (780f, 930f) })
            {
                var bars = AddRefText("Bars", panel, "=", 130, new Color(1f, 0.72f, 0.12f), bx0, 560, bx1, 665, Ink, 0.2f).GetComponent<TextMeshProUGUI>();
                bars.fontStyle = FontStyles.Italic;
            }
            var resume = AddLabeledButton("ResumeButton", overlay, "btn_big_yellow.png", 200, 690, 880, 910, "RESUME", 86, Cream,
                new Color(0.6f, 0.33f, 0.04f), "icon_play.png", Cream);
            var restart = AddSquareButton("RestartButton", overlay, 225, 975, 515, 1250, "icon_restart.png", "RESTART");
            var home = AddSquareButton("HomeButton", overlay, 565, 975, 855, 1250, "icon_home.png", "HOME");
            AddPopIn(overlay, panel, resume, restart, home);

            var view = overlay.gameObject.AddComponent<PauseView>();
            SetRefs(view, ("resume", resume), ("restart", restart), ("home", home));
            overlay.gameObject.SetActive(false);
            return view;
        }

        // ---------- result ----------

        private static ResultView CreateResultPanel(RectTransform canvas)
        {
            var root = AddRect("ResultPanel", canvas, stretch: true);

            var victory = AddScreen("Victory", root, "bg_victory.png");
            var vPanel = AddPic("Panel", victory, "panel_main.png", 63, 350, 1017, 1720);
            AddPic("Trophy", victory, "emblem_trophy.png", 290, 120, 790, 420);
            AddPic("Ribbon", victory, "ribbon_victory.png", 150, 440, 930, 640);
            AddRefText("Title", victory, "VICTORY!", 96, Color.white, 300, 482, 780, 580, new Color(0.45f, 0.18f, 0.02f), 0.32f); // fits the ribbon band
            InfoRow(victory, "ReactorRow", 655, "Reactor secured", "icon_reactor.png", "/Reactor/active.png");
            var victoryInfo = InfoRow(victory, "DestroyedRow", 793, "Destroyed 8/8", "icon_destroyed.png", "/VFX/Wave2/wreck_standard.png");
            var victoryTime = InfoRow(victory, "TimeRow", 931, "Time 0:41", "icon_timer.png", null);
            var vPlay = AddLabeledButton("NextButton", victory, "btn_big_yellow.png", 175, 1060, 905, 1300, "NEXT", 100, Cream,
                new Color(0.6f, 0.33f, 0.04f));
            var vRestart = AddSquareButton("RestartButton", victory, 225, 1335, 515, 1595, "icon_restart.png", "RESTART");
            var vHome = AddSquareButton("HomeButton", victory, 565, 1335, 855, 1595, "icon_home.png", "HOME");
            AddPopIn(victory, vPanel, vPlay, vRestart, vHome);
            AddPulse(vPlay.transform, 0.03f);

            var defeat = AddScreen("Defeat", root, "bg_defeat.png");
            var dPanel = AddPic("Panel", defeat, "panel_main.png", 46, 290, 1034, 1750);
            AddPic("Scene", defeat, "defeat_scene.png", 125, 600, 955, 905);
            AddPic("Emblem", defeat, "emblem_skull_shield.png", 250, 40, 830, 340);
            AddPic("Ribbon", defeat, "ribbon_defeat.png", 125, 390, 955, 590);
            AddRefText("Title", defeat, "DEFEAT", 96, Color.white, 300, 432, 780, 530, new Color(0.4f, 0.04f, 0.03f), 0.32f); // fits the ribbon band
            InfoRow(defeat, "ReactorRow", 935, "Reactor breached", "icon_breach.png", "/Reactor/critical.png");
            var defeatInfo = InfoRow(defeat, "DestroyedRow", 1070, "Destroyed 0/8", "icon_destroyed.png", "/VFX/Wave2/wreck_standard.png");
            var dRetry = AddLabeledButton("RetryButton", defeat, "btn_big_red.png", 195, 1215, 885, 1400, "RETRY", 84, Color.white,
                new Color(0.4f, 0.04f, 0.03f), "icon_restart.png", Cream);
            var dHome = AddSquareButton("HomeButton", defeat, 235, 1430, 505, 1640, "icon_home.png", "HOME");
            var dSettings = AddSquareButton("SettingsButton", defeat, 575, 1430, 845, 1640, "icon_settings.png", "SETTINGS");
            AddPopIn(defeat, dPanel, dRetry, dHome, dSettings);

            var view = root.gameObject.AddComponent<ResultView>();
            SetRefs(view,
                ("victoryRoot", victory.gameObject),
                ("defeatRoot", defeat.gameObject),
                ("victoryInfo", victoryInfo),
                ("defeatInfo", defeatInfo),
                ("victoryTime", victoryTime),
                ("settings", dSettings),
                ("next", vPlay));
            SetArray(view, "replayButtons", vRestart, dRetry);
            SetArray(view, "homeButtons", vHome, dHome);
            root.gameObject.SetActive(false);
            return view;
        }

        /// <summary>Dark stat row with centred text; returns the text so the view can fill it in.</summary>
        /// <summary>Stat row: icon, divider, text. Icon = kit icon_* (Wave 4b) or an in-game sprite until it arrives.</summary>
        private static TextMeshProUGUI InfoRow(Transform parent, string name, float y0, string text, string icon, string fallback)
        {
            var row = AddPic(name, parent, "panel_row.png", 170, y0, 910, y0 + 125);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + KitArt + icon)
                ?? (fallback != null ? AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + fallback) : null);
            if (sprite != null)
            {
                var ic = AddRect("Icon", row, stretch: false);
                PlaceRef(ic, 215, y0 + 22, 325, y0 + 103);
                Rebase(ic, row);
                var img = ic.gameObject.AddComponent<Image>();
                img.sprite = sprite;
                img.preserveAspect = true;
                img.raycastTarget = false;
                var line = AddImage("Divider", row, new Color(1f, 1f, 1f, 0.18f), stretch: false);
                PlaceRef(line, 355, y0 + 22, 359, y0 + 103);
                Rebase(line, row);
            }
            var t = AddRefText("Text", row, text, 52, Cream, 385, y0 + 27, 880, y0 + 98, Ink, 0.32f).GetComponent<TextMeshProUGUI>();
            t.alignment = TextAlignmentOptions.Left;
            return t;
        }

        /// <summary>Entrance animation: fade + overshoot on target, buttons pop one after another.</summary>
        private static void AddPopIn(Transform root, Transform target, params Component[] stagger)
        {
            var pop = root.gameObject.AddComponent<PopIn>();
            SetRefs(pop, ("target", target));
            var rts = new Object[stagger.Length];
            for (var i = 0; i < stagger.Length; i++) rts[i] = stagger[i].transform;
            SetArray(pop, "stagger", rts);
        }

        private static void AddPulse(Transform t, float scale, float speed = 3f)
        {
            var p = t.gameObject.AddComponent<IdlePulse>();
            var so = new SerializedObject(p);
            so.FindProperty("scaleAmount").floatValue = scale;
            so.FindProperty("speed").floatValue = speed;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object target, string field, params Object[] values)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            prop.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
