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
    /// Generates Resources/ProjectContext.prefab, the Bootstrap, MainMenu and Gameplay scenes
    /// with SceneContexts and reference-matched UI, and Build Settings. Safe to re-run: overwrites only these assets.
    /// </summary>
    public static partial class ProjectSetupTool
    {
        private const string Root = "Assets/RoboConvoy";
        private const string ScenesDir = Root + "/Scenes";
        private const string ResourcesDir = Root + "/Resources";
        private const string ProjectContextPath = ResourcesDir + "/ProjectContext.prefab";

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

            File.WriteAllText(VersionStampPath, GeneratorVersion.ToString());
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(bootstrap);
            Debug.Log("[RoboConvoy] ProjectContext, Bootstrap, MainMenu and Gameplay generated.");
        }

        /// <summary>Bump when the generated scenes/prefabs change so open projects regenerate automatically.</summary>
        public const int GeneratorVersion = 12;
        private const string VersionStampPath = "ProjectSettings/RoboConvoyGenerator.txt";

        public static bool IsUpToDate() =>
            ScenesExist() && File.Exists(VersionStampPath) && File.ReadAllText(VersionStampPath).Trim() == GeneratorVersion.ToString();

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

            // Main menu: MainMenu_Portrait 1:1 (profile, currencies, stats and shop row removed per spec §4).
            var menuRoot = AddScreen("MainMenu", canvas, "Menu/background.png");
            AddRefText("Title", menuRoot, "THE LAST\nFRONTIER", 92, Color.white, 60, 28, 870, 222, Navy, 0.28f)
                .GetComponent<TextMeshProUGUI>().lineSpacing = -12f;
            var settings = AddPicButton("SettingsButton", menuRoot, "Menu/btn_settings.png", 890, 162, 1046, 312);
            var play = AddPicButton("PlayButton", menuRoot, "Menu/btn_play.png", 148, 1205, 934, 1502);
            AddPulse(play.transform, 0.035f);
            AddPopIn(menuRoot, menuRoot.Find("Title"), play, settings);

            var menuView = menuRoot.gameObject.AddComponent<MainMenuView>();
            // Level selector in the panel under Play (the reference had a shop row there; cut per spec).
            var levelLabel = AddRefText("LevelLabel", menuRoot, "LEVEL 1", 64, Color.white, 240, 1560, 840, 1740, Navy, 0.25f);
            levelLabel.GetComponent<TextMeshProUGUI>().lineSpacing = -8f;
            var prev = AddArrowButton("PrevLevel", menuRoot, 80, 1580, 220, 1720, -90f);
            var next = AddArrowButton("NextLevel", menuRoot, 860, 1580, 1000, 1720, 90f);
            SetRefs(menuView, ("play", play), ("settings", settings), ("root", menuRoot.gameObject),
                ("prevLevel", prev), ("nextLevel", next), ("levelLabel", levelLabel.GetComponent<TextMeshProUGUI>()));

            var settingsView = CreateSettingsPanel(canvas);

            var contextGo = new GameObject("SceneContext");
            var sceneContext = contextGo.AddComponent<SceneContext>();
            var installer = contextGo.AddComponent<MainMenuInstaller>();
            SetRefs(installer, ("mainMenuView", menuView), ("settingsPanelView", settingsView), ("levelCatalog", GetOrCreateCatalog()));
            sceneContext.Installers = new MonoInstaller[] { installer };

            var path = ScenesDir + "/" + SceneNames.MainMenu + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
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

        private static RectTransform AddImage(string name, Transform parent, Color color, bool stretch)
        {
            var rt = AddRect(name, parent, stretch);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return rt;
        }

        private static RectTransform AddText(string name, Transform parent, string text, float size, Color color)
        {
            var rt = AddRect(name, parent, stretch: false);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            FontKit.Apply(tmp, new Color(0.06f, 0.1f, 0.2f), 0.2f);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return rt;
        }

        private static void Place(Transform t, Vector2 anchor, Vector2 size)
        {
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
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
