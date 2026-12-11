using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy.Editor
{
    /// <summary>
    /// Screens laid out 1:1 with the approved references (ArtSource/References, 1080x1920 space).
    /// Each screen is its reference background plus interactive pieces cut from the same reference
    /// and placed at the same pixel rectangle, so the result matches the mock-up exactly.
    /// </summary>
    public static partial class ProjectSetupTool
    {
        private const string ScreensArt = "/Screens/";
        private const float RefWidth = 1080f, RefHeight = 1920f;
        private static readonly Color PressedTint = new Color(0.82f, 0.82f, 0.82f);

        // ---------- layout helpers (reference pixel space, origin top-left) ----------

        /// <summary>Full-screen reference background: an exact 1080x1920 frame plus an envelope fill for other aspects.</summary>
        private static RectTransform AddScreen(string name, Transform parent, string background)
        {
            var root = AddRect(name, parent, stretch: true);
            var fill = AddRect("BackFill", root, stretch: false);
            Place(fill, new Vector2(0.5f, 0.5f), new Vector2(RefWidth, RefHeight));
            var fillImage = fill.gameObject.AddComponent<Image>();
            fillImage.sprite = ScreenSprite(background);
            var fitter = fill.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = RefWidth / RefHeight;
            AddPic("Background", root, background, 0, 0, RefWidth, RefHeight);
            return root;
        }

        /// <summary>Image at a reference-space rectangle, anchored to the parent's centre.</summary>
        private static RectTransform AddPic(string name, Transform parent, string art, float x0, float y0, float x1, float y1)
        {
            var rt = AddRect(name, parent, stretch: false);
            PlaceRef(rt, x0, y0, x1, y1);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = ScreenSprite(art);
            img.raycastTarget = false;
            return rt;
        }

        private static Button AddPicButton(string name, Transform parent, string art, float x0, float y0, float x1, float y1)
        {
            var rt = AddPic(name, parent, art, x0, y0, x1, y1);
            var img = rt.GetComponent<Image>();
            img.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            var colors = button.colors;
            colors.pressedColor = PressedTint;
            colors.disabledColor = Color.white;
            button.colors = colors;
            // No PressScale here: these pictures are cut from the reference screens together with their
            // background, so scaling would reveal the rectangle. Re-enable once the UI has transparent art.
            return button;
        }

        private static RectTransform AddRefText(string name, Transform parent, string text, float size, Color color,
            float x0, float y0, float x1, float y1, Color outline, float outlineWidth = 0.2f)
        {
            var rt = AddText(name, parent, text, size, color);
            PlaceRef(rt, x0, y0, x1, y1);
            var tmp = rt.GetComponent<TextMeshProUGUI>();
            FontKit.Apply(tmp, outline, outlineWidth);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            // Lilita One is wider than the reference font: shrink to fit the reference rect instead of overflowing.
            tmp.enableAutoSizing = true;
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

        private static Sprite ScreenSprite(string art)
        {
            var path = ArtDir + ScreensArt + art;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {path}");
            return sprite;
        }

        // ---------- settings (MainMenu_/Settings_Portrait) ----------

        private static SettingsPanelView CreateSettingsPanel(RectTransform parent)
        {
            var screen = AddScreen("SettingsPanel", parent, "Settings/background.png");

            var sfx = AddRefToggle("SfxToggle", screen, 668, 585, 862, 695);
            var music = AddRefToggle("MusicToggle", screen, 668, 777, 862, 887);
            var haptics = AddRefToggle("VibrationToggle", screen, 668, 970, 862, 1080);

            var slider = AddRect("MasterVolumeSlider", screen, stretch: false);
            PlaceRef(slider, 338, 1196, 866, 1254);
            var fillArea = AddRect("Fill Area", slider, stretch: true);
            fillArea.offsetMax = new Vector2(-40, 0);
            var fill = AddImage("Fill", fillArea, Color.white, stretch: true);
            fill.GetComponent<Image>().sprite = ScreenSprite("Settings/slider_fill.png");
            fill.GetComponent<Image>().raycastTarget = false;
            var handleArea = AddRect("Handle Slide Area", slider, stretch: true);
            handleArea.offsetMin = new Vector2(40, 0);
            handleArea.offsetMax = new Vector2(-40, 0);
            var handle = AddImage("Handle", handleArea, Color.white, stretch: false);
            handle.GetComponent<Image>().sprite = ScreenSprite("Settings/slider_handle.png");
            handle.sizeDelta = new Vector2(86, 95);
            var hit = slider.gameObject.AddComponent<Image>();
            hit.color = Color.clear; // touch area over the whole track
            var sliderComp = slider.gameObject.AddComponent<Slider>();
            sliderComp.fillRect = fill;
            sliderComp.handleRect = handle;
            sliderComp.targetGraphic = handle.GetComponent<Image>();
            sliderComp.minValue = 0f;
            sliderComp.maxValue = 1f;
            sliderComp.value = SettingsService.DefaultMasterVolume;

            var back = AddPicButton("BackButton", screen, "Settings/btn_back.png", 330, 1395, 750, 1575);

            var view = screen.gameObject.AddComponent<SettingsPanelView>();
            SetRefs(view, ("music", music), ("sfx", sfx), ("haptics", haptics), ("masterVolume", sliderComp), ("back", back));
            screen.gameObject.SetActive(false);
            return view;
        }

        private static Toggle AddRefToggle(string name, Transform parent, float x0, float y0, float x1, float y1)
        {
            var off = AddPic(name, parent, "Settings/toggle_off.png", x0, y0, x1, y1);
            var offImage = off.GetComponent<Image>();
            offImage.raycastTarget = true;
            var on = AddImage("On", off, Color.white, stretch: true);
            var onImage = on.GetComponent<Image>();
            onImage.sprite = ScreenSprite("Settings/toggle_on.png");
            onImage.raycastTarget = false;
            var toggle = off.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = offImage;
            toggle.graphic = onImage;
            toggle.toggleTransition = Toggle.ToggleTransition.None;
            toggle.isOn = true;
            return toggle;
        }

        // ---------- pause (Pause_Portrait) ----------

        private static PauseView CreatePausePanel(RectTransform canvas)
        {
            var overlay = AddImage("PausePanel", canvas, new Color(0.05f, 0.03f, 0.02f, 0.35f), stretch: true); // blocks gameplay input
            AddPic("Panel", overlay, "Pause/panel.png", 100, 330, 980, 1430);
            var resume = AddPicButton("ResumeButton", overlay, "Pause/btn_resume.png", 226, 668, 854, 902);
            var restart = AddPicButton("RestartButton", overlay, "Pause/btn_restart.png", 236, 962, 508, 1210);
            var home = AddPicButton("HomeButton", overlay, "Pause/btn_home.png", 566, 962, 842, 1210);
            AddPopIn(overlay, overlay.Find("Panel"), resume, restart, home);

            var view = overlay.gameObject.AddComponent<PauseView>();
            SetRefs(view, ("resume", resume), ("restart", restart), ("home", home));
            overlay.gameObject.SetActive(false);
            return view;
        }

        // ---------- result (Victory_/Defeat_Portrait) ----------

        private static ResultView CreateResultPanel(RectTransform canvas)
        {
            var root = AddRect("ResultPanel", canvas, stretch: true);

            var victory = AddScreen("Victory", root, "Result/victory_bg.png");
            AddRefText("Title", victory, "VICTORY!", 74, Color.white, 300, 540, 780, 640, new Color(0.55f, 0.27f, 0.02f), 0.3f);
            var victoryInfo = AddRefText("Info", victory, "Reactor secured\nDestroyed 8/8", 58, Color.white,
                180, 760, 900, 1090, new Color(0.08f, 0.09f, 0.16f));
            var vPlay = AddPicButton("PlayAgainButton", victory, "Result/btn_victory_play.png", 232, 1180, 848, 1355);
            var vRestart = AddPicButton("RestartButton", victory, "Result/btn_victory_restart.png", 234, 1374, 502, 1506);
            var vHome = AddPicButton("HomeButton", victory, "Result/btn_victory_home.png", 578, 1374, 846, 1506);
            AddPopIn(victory, victoryInfo, vPlay, vRestart, vHome);
            AddPulse(vPlay.transform, 0.035f);

            var defeat = AddScreen("Defeat", root, "Result/defeat_bg.png");
            var defeatInfo = AddRefText("Info", defeat, "Reactor breached  ·  Destroyed 0/8", 40, new Color(1f, 0.86f, 0.8f),
                120, 1110, 960, 1175, new Color(0.15f, 0.05f, 0.05f));
            var dRetry = AddPicButton("RetryButton", defeat, "Result/btn_defeat_retry.png", 228, 1190, 852, 1414);
            var dHome = AddPicButton("HomeButton", defeat, "Result/btn_defeat_home.png", 204, 1450, 508, 1630);
            var dSettings = AddPicButton("SettingsButton", defeat, "Result/btn_defeat_settings.png", 570, 1450, 876, 1630);
            AddPopIn(defeat, defeatInfo, dRetry, dHome, dSettings);

            var view = root.gameObject.AddComponent<ResultView>();
            SetRefs(view,
                ("victoryRoot", victory.gameObject),
                ("defeatRoot", defeat.gameObject),
                ("victoryInfo", victoryInfo.GetComponent<TextMeshProUGUI>()),
                ("defeatInfo", defeatInfo.GetComponent<TextMeshProUGUI>()),
                ("settings", dSettings),
                ("next", vPlay));
            SetArray(view, "replayButtons", vRestart, dRetry);
            SetArray(view, "homeButtons", vHome, dHome);
            root.gameObject.SetActive(false);
            return view;
        }

        /// <summary>Entrance animation: fade + overshoot on target, buttons pop one after another.</summary>
        private static void AddPopIn(Transform root, Transform target, params Component[] stagger)
        {
            stagger = new Component[0]; // see AddPicButton: no scaling of reference-cut pictures for now
            var pop = root.gameObject.AddComponent<PopIn>();
            SetRefs(pop, ("target", target));
            var rts = new Object[stagger.Length];
            for (var i = 0; i < stagger.Length; i++) rts[i] = stagger[i].transform;
            SetArray(pop, "stagger", rts);
        }

        private static void AddPulse(Transform t, float scale, float speed = 3f)
        {
            return; // see AddPicButton: no scaling of reference-cut pictures for now
            var p = t.gameObject.AddComponent<IdlePulse>();
            var so = new SerializedObject(p);
            so.FindProperty("scaleAmount").floatValue = scale;
            so.FindProperty("speed").floatValue = speed;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>FTUE arrow art (points down) rotated into a left/right button.</summary>
        private static Button AddArrowButton(string name, Transform parent, float x0, float y0, float x1, float y1, float angle)
        {
            var rt = AddRect(name, parent, stretch: false);
            PlaceRef(rt, x0, y0, x1, y1);
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave3/ftue_arrow.png");
            img.preserveAspect = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            var colors = button.colors;
            colors.pressedColor = PressedTint;
            button.colors = colors;
            rt.gameObject.AddComponent<PressScale>();
            return button;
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
