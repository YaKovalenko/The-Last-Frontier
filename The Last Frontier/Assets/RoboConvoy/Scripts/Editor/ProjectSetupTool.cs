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
        /// <summary>App icon (all platforms) and splash logo from Art/Branding.</summary>
        private static void ConfigureBranding()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtDir + "/Branding/app_icon.png");
            if (icon != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            var splash = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Branding/splash.png");
            if (splash == null) return;
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.08f, 0.09f, 0.16f);
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2.5f, splash) };
        }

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
            ConfigureBranding();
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
        public const int GeneratorVersion = 31;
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

        private const string AudioDir = "Assets/RoboConvoy/Audio";

        /// <summary>Collects every clip under Audio/ into one library asset (rebuilt each generation).</summary>
        private static AudioLibrary CreateAudioLibrary()
        {
            var path = AudioDir + "/AudioLibrary.asset";
            var lib = AssetDatabase.LoadAssetAtPath<AudioLibrary>(path);
            if (lib == null)
            {
                lib = ScriptableObject.CreateInstance<AudioLibrary>();
                AssetDatabase.CreateAsset(lib, path);
            }
            var guids = AssetDatabase.FindAssets("t:AudioClip", new[] { AudioDir });
            var so = new SerializedObject(lib);
            var arr = so.FindProperty("clips");
            arr.arraySize = guids.Length;
            for (var i = 0; i < guids.Length; i++)
                arr.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guids[i]));
            so.ApplyModifiedPropertiesWithoutUndo();
            return lib;
        }

        private static void CreateProjectContext()
        {
            var go = new GameObject("ProjectContext");
            var context = go.AddComponent<ProjectContext>();
            var bootstrap = go.AddComponent<AppBootstrap>();
            var installer = go.AddComponent<AppInstaller>();

            var so = new SerializedObject(installer);
            so.FindProperty("bootstrap").objectReferenceValue = bootstrap;
            so.FindProperty("audioLibrary").objectReferenceValue = CreateAudioLibrary();
            so.ApplyModifiedPropertiesWithoutUndo();

            context.Installers = new MonoInstaller[] { installer };

            PrefabUtility.SaveAsPrefabAsset(go, ProjectContextPath);
            Object.DestroyImmediate(go);
        }

        private static string CreateMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Music").AddComponent<MusicCue>();
            CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas();

            // Main menu from the UI kit, laid out like ArtSource/Generated/Wave4 (no currencies / shop / profile per spec §4).
            var menuRoot = AddScreen("MainMenu", canvas, "bg_menu.png");
            var titlePlate = AddPic("TitlePlate", menuRoot, "panel_level_select.png", 95, 175, 985, 545);
            AddRefText("TitleTop", titlePlate, "THE LAST", 124, Cream, 170, 225, 910, 355, Ink, 0.36f).GetComponent<TextMeshProUGUI>().characterSpacing = 8f;
            var frontier = AddRefText("TitleBottom", titlePlate, "FRONTIER", 200, Color.white, 125, 335, 955, 510, Ink, 0.36f).GetComponent<TextMeshProUGUI>();
            frontier.characterSpacing = 8f;
            frontier.enableVertexGradient = true; // yellow to orange, like the logo in the mock-up
            frontier.colorGradient = new VertexGradient(new Color(1f, 0.96f, 0.45f), new Color(1f, 0.96f, 0.45f), new Color(0.98f, 0.4f, 0.02f), new Color(0.98f, 0.4f, 0.02f));
            var settings = AddPicButton("SettingsButton", menuRoot, "btn_settings.png", 944, 24, 1064, 144);
            var play = AddLabeledButton("PlayButton", menuRoot, "btn_big_yellow.png", 110, 1120, 970, 1430, null, 0, Cream, Ink, "icon_play.png", IconOnYellow);
            AddPulse(play.transform, 0.035f);

            var menuView = menuRoot.gameObject.AddComponent<MainMenuView>();
            var selector = AddPic("LevelSelect", menuRoot, "panel_level_select.png", 75, 1470, 1005, 1745);
            var levelLabel = AddRefText("LevelLabel", selector, "LEVEL 1\n<size=50%>DESERT OUTPOST</size>", 90, Cream, 300, 1522, 780, 1700, Ink, 0.32f);
            levelLabel.GetComponent<TextMeshProUGUI>().lineSpacing = -10f;
            var prev = AddLabeledButton("PrevLevel", menuRoot, "btn_square_blue.png", 120, 1520, 300, 1695, null, 0, Cream, Ink, "icon_play.png", Cream);
            prev.transform.Find("Icon").localRotation = Quaternion.Euler(0f, 0f, 180f);
            var next = AddLabeledButton("NextLevel", menuRoot, "btn_square_blue.png", 780, 1520, 960, 1695, null, 0, Cream, Ink, "icon_play.png", Cream);
            foreach (var b in new[] { prev, next })
            {
                var snd = new SerializedObject(b.GetComponent<UiSound>());
                snd.FindProperty("click").stringValue = "ui_level_switch";
                snd.ApplyModifiedPropertiesWithoutUndo();
            }
            AddPopIn(menuRoot, titlePlate, play, selector, settings);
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
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // whole 1080x1920 layout always fits: tall phones by width, wide screens by height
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
