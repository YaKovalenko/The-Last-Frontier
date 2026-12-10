using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace RoboConvoy.Editor
{
    /// <summary>
    /// Generates the stage-2 skeleton: Resources/ProjectContext.prefab, MainMenu and Gameplay scenes
    /// with SceneContexts and placeholder UI, and Build Settings. Safe to re-run: overwrites only these assets.
    /// </summary>
    public static partial class ProjectSetupTool
    {
        private const string Root = "Assets/RoboConvoy";
        private const string ScenesDir = Root + "/Scenes";
        private const string ResourcesDir = Root + "/Resources";
        private const string ProjectContextPath = ResourcesDir + "/ProjectContext.prefab";
        private const string UiArt = Root + "/Art/UI";

        private static readonly Color Sand = new Color(0.96f, 0.78f, 0.52f);
        private static readonly Color Navy = new Color(0.15f, 0.19f, 0.27f);

        [MenuItem("RoboConvoy/Setup/Reimport Art As Sprites")]
        public static void ReimportArt()
        {
            AssetDatabase.ImportAsset(ArtImportPostprocessor.ArtRoot,
                ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }

        [MenuItem("RoboConvoy/Setup/Generate Project Context And Scenes")]
        public static void Generate()
        {
            if (TMP_Settings.defaultFontAsset == null)
            {
                EditorUtility.DisplayDialog("TextMeshPro",
                    "Import TMP Essential Resources first (Window > TextMeshPro > Import TMP Essential Resources), then run this again.",
                    "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            ReimportArt();
            Directory.CreateDirectory(ScenesDir);
            Directory.CreateDirectory(ResourcesDir);

            CreateProjectContext();
            var bootstrap = CreateBootstrapScene();
            var menu = CreateMainMenuScene();
            var gameplay = CreateGameplayScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(bootstrap, true),
                new EditorBuildSettingsScene(menu, true),
                new EditorBuildSettingsScene(gameplay, true),
            };

            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(bootstrap);
            Debug.Log("[RoboConvoy] ProjectContext, Bootstrap, MainMenu and Gameplay generated.");
        }

        public static bool ScenesExist() =>
            File.Exists(ScenePath(SceneNames.Bootstrap)) &&
            File.Exists(ScenePath(SceneNames.MainMenu)) &&
            File.Exists(ScenePath(SceneNames.Gameplay));

        private static string ScenePath(string name) => $"{ScenesDir}/{name}.unity";

        private static string CreateBootstrapScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = CreateCamera();
            camera.backgroundColor = Navy;

            var contextGo = new GameObject("SceneContext");
            var sceneContext = contextGo.AddComponent<SceneContext>();
            var installer = contextGo.AddComponent<BootstrapInstaller>();
            sceneContext.Installers = new MonoInstaller[] { installer };

            var path = ScenePath(SceneNames.Bootstrap);
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static void CreateProjectContext()
        {
            var go = new GameObject("ProjectContext");
            var context = go.AddComponent<ProjectContext>();
            var bootstrap = go.AddComponent<AppBootstrap>();
            var installer = go.AddComponent<AppInstaller>();

            var so = new SerializedObject(installer);
            so.FindProperty("bootstrap").objectReferenceValue = bootstrap;
            so.ApplyModifiedPropertiesWithoutUndo();

            context.Installers = new MonoInstaller[] { installer };

            PrefabUtility.SaveAsPrefabAsset(go, ProjectContextPath);
            Object.DestroyImmediate(go);
        }

        private static string CreateMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas();

            AddImage("Background", canvas, Sand, stretch: true);
            CreateMenuDecor(canvas);
            var safe = AddSafeArea(canvas);

            // Main menu
            var menuRoot = AddRect("MainMenu", safe, stretch: true);
            var title = AddText("Title", menuRoot, "THE LAST\nFRONTIER", 130, Color.white);
            Place(title, new Vector2(0.5f, 0.78f), new Vector2(1000, 380));
            var titleText = title.GetComponent<TextMeshProUGUI>();
            titleText.lineSpacing = -20f;
            titleText.outlineWidth = 0.25f;
            titleText.outlineColor = Navy;
            var play = AddButton("PlayButton", menuRoot, "PLAY", "Buttons/primary.png", new Vector2(640, 200), 80);
            Place(play.transform, new Vector2(0.5f, 0.40f), new Vector2(640, 200));
            var settings = AddButton("SettingsButton", menuRoot, "SETTINGS", "Buttons/secondary.png", new Vector2(520, 160), 56);
            Place(settings.transform, new Vector2(0.5f, 0.28f), new Vector2(520, 160));

            var menuView = menuRoot.gameObject.AddComponent<MainMenuView>();
            SetRefs(menuView, ("play", play), ("settings", settings), ("root", menuRoot.gameObject));

            var settingsView = CreateSettingsPanel(safe);

            var contextGo = new GameObject("SceneContext");
            var sceneContext = contextGo.AddComponent<SceneContext>();
            var installer = contextGo.AddComponent<MainMenuInstaller>();
            SetRefs(installer, ("mainMenuView", menuView), ("settingsPanelView", settingsView));
            sceneContext.Installers = new MonoInstaller[] { installer };

            var path = ScenesDir + "/" + SceneNames.MainMenu + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static SettingsPanelView CreateSettingsPanel(RectTransform parent)
        {
            var panel = AddImage("SettingsPanel", parent, Color.white, stretch: false, sprite: "Panels/panel_large.png");
            Place(panel, new Vector2(0.5f, 0.5f), new Vector2(900, 1200));

            var title = AddText("Title", panel, "SETTINGS", 80, Navy);
            Place(title, new Vector2(0.5f, 0.88f), new Vector2(800, 140));

            var music = AddToggle("MusicToggle", panel, "Music", 0.72f);
            var sfx = AddToggle("SfxToggle", panel, "Sound Effects", 0.60f);
            var haptics = AddToggle("VibrationToggle", panel, "Vibration", 0.48f);

            var volumeLabel = AddText("VolumeLabel", panel, "Master Volume", 48, Navy);
            Place(volumeLabel, new Vector2(0.5f, 0.37f), new Vector2(700, 80));
            var slider = AddSlider("MasterVolumeSlider", panel);
            Place(slider.transform, new Vector2(0.5f, 0.30f), new Vector2(680, 60));

            var back = AddButton("BackButton", panel, "BACK", "Buttons/secondary.png", new Vector2(480, 150), 56);
            Place(back.transform, new Vector2(0.5f, 0.12f), new Vector2(480, 150));

            var view = panel.gameObject.AddComponent<SettingsPanelView>();
            SetRefs(view, ("music", music), ("sfx", sfx), ("haptics", haptics), ("masterVolume", slider), ("back", back));
            panel.gameObject.SetActive(false);
            return view;
        }

        // ---------- builders ----------

        private static Camera CreateCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Sand;
            go.transform.position = new Vector3(0, 0, -10);
            return cam;
        }

        private static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        private static RectTransform CreateCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
            go.AddComponent<GraphicRaycaster>();
            return (RectTransform)go.transform;
        }

        private static RectTransform AddSafeArea(RectTransform canvas)
        {
            var rt = AddRect("SafeArea", canvas, stretch: true);
            rt.gameObject.AddComponent<SafeAreaFitter>();
            return rt;
        }

        private static RectTransform AddRect(string name, Transform parent, bool stretch)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            if (stretch)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
            }
            return rt;
        }

        private static RectTransform AddImage(string name, Transform parent, Color color, bool stretch, string sprite = null)
        {
            var rt = AddRect(name, parent, stretch);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (sprite != null) img.sprite = LoadSprite(sprite);
            return rt;
        }

        private static RectTransform AddText(string name, Transform parent, string text, float size, Color color)
        {
            var rt = AddRect(name, parent, stretch: false);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return rt;
        }

        private static Button AddButton(string name, Transform parent, string label, string sprite, Vector2 size, float fontSize)
        {
            var rt = AddImage(name, parent, Color.white, stretch: false, sprite: sprite);
            rt.sizeDelta = size;
            var button = rt.gameObject.AddComponent<Button>();
            var text = AddText("Label", rt, label, fontSize, Color.white);
            text.anchorMin = Vector2.zero;
            text.anchorMax = Vector2.one;
            text.offsetMin = text.offsetMax = Vector2.zero;
            return button;
        }

        private static Toggle AddToggle(string name, RectTransform panel, string label, float y)
        {
            var row = AddRect(name, panel, stretch: false);
            Place(row, new Vector2(0.5f, y), new Vector2(760, 110));

            var text = AddText("Label", row, label, 52, Navy);
            text.anchorMin = new Vector2(0, 0);
            text.anchorMax = new Vector2(0.65f, 1);
            text.offsetMin = text.offsetMax = Vector2.zero;
            text.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.MidlineLeft;

            var track = AddImage("Track", row, Color.white, stretch: false, sprite: "Controls/toggle_track_off.png");
            track.anchorMin = track.anchorMax = new Vector2(1, 0.5f);
            track.pivot = new Vector2(1, 0.5f);
            track.sizeDelta = new Vector2(200, 100);

            var on = AddImage("On", track, Color.white, stretch: true, sprite: "Controls/toggle_track_on.png");

            var toggle = row.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = track.GetComponent<Image>();
            toggle.graphic = on.GetComponent<Image>();
            toggle.isOn = true;
            return toggle;
        }

        private static Slider AddSlider(string name, RectTransform parent)
        {
            var root = AddRect(name, parent, stretch: false);
            var bg = AddImage("Track", root, Color.white, stretch: true, sprite: "Controls/slider_track.png");

            var fillArea = AddRect("Fill Area", root, stretch: true);
            var fill = AddImage("Fill", fillArea, Color.white, stretch: true, sprite: "Controls/slider_fill.png");

            var handleArea = AddRect("Handle Slide Area", root, stretch: true);
            var handle = AddImage("Handle", handleArea, Color.white, stretch: false, sprite: "Controls/toggle_thumb.png");
            handle.sizeDelta = new Vector2(90, 90);

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = SettingsService.DefaultMasterVolume;
            bg.GetComponent<Image>().raycastTarget = true;
            return slider;
        }

        private static void Place(Transform t, Vector2 anchor, Vector2 size)
        {
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }

        private static Sprite LoadSprite(string relative)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiArt + "/" + relative);
            if (sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {UiArt}/{relative}");
            return sprite;
        }

        private static void SetRefs(Object target, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in refs)
            {
                var prop = so.FindProperty(field);
                if (prop == null) { Debug.LogError($"[RoboConvoy] {target.GetType().Name}.{field} not found"); continue; }
                prop.objectReferenceValue = value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
