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
    public static class ProjectSetupTool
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
            var menu = CreateMainMenuScene();
            var gameplay = CreateGameplayScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(menu, true),
                new EditorBuildSettingsScene(gameplay, true),
            };

            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(menu);
            Debug.Log("[RoboConvoy] ProjectContext, MainMenu and Gameplay generated.");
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
            var safe = AddSafeArea(canvas);

            // Main menu
            var menuRoot = AddRect("MainMenu", safe, stretch: true);
            var title = AddText("Title", menuRoot, "ROBO CONVOY", 120, Navy);
            Place(title, new Vector2(0.5f, 0.75f), new Vector2(1000, 200));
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

        private static string CreateGameplayScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas();
            var safe = AddSafeArea(canvas);

            var hud = AddRect("PlaceholderHud", safe, stretch: true);
            var label = AddText("Status", hud, "LEVEL 1", 56, Navy);
            label.anchorMin = label.anchorMax = new Vector2(0.5f, 1f);
            label.pivot = new Vector2(0.5f, 1f);
            label.anchoredPosition = new Vector2(0, -30);
            label.sizeDelta = new Vector2(1000, 160);
            var retry = AddButton("RetryButton", hud, "RETRY", "Buttons/primary_small.png", new Vector2(300, 110), 40);
            retry.GetComponent<RectTransform>().anchorMin = retry.GetComponent<RectTransform>().anchorMax = new Vector2(0.3f, 0f);
            retry.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 90);
            var home = AddButton("HomeButton", hud, "HOME", "Buttons/secondary_small.png", new Vector2(300, 110), 40);
            home.GetComponent<RectTransform>().anchorMin = home.GetComponent<RectTransform>().anchorMax = new Vector2(0.7f, 0f);
            home.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 90);
            var view = hud.gameObject.AddComponent<GameplayPlaceholderView>();
            SetRefs(view, ("status", label.GetComponent<TextMeshProUGUI>()), ("retry", retry), ("home", home));

            var level = CreateLevelDefinition();

            var contextGo = new GameObject("SceneContext");
            var sceneContext = contextGo.AddComponent<SceneContext>();
            var installer = contextGo.AddComponent<GameplayInstaller>();
            SetRefs(installer,
                ("placeholderView", view),
                ("levelConfig", GetOrCreateLevelConfig()),
                ("levelDefinition", level),
                ("modulePrefab", CreateModulePrefab()),
                ("gameplayCamera", camera),
                ("projectilePrefab", CreateProjectilePrefab()),
                ("projectileRoot", new GameObject("Projectiles").transform),
                ("turretView", CreateTurretView(level.TurretPivot)));
            sceneContext.Installers = new MonoInstaller[] { installer };

            var path = ScenesDir + "/" + SceneNames.Gameplay + ".unity";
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

        // ---------- gameplay ----------

        private const string ConfigsDir = Root + "/Configs";
        private const string PrefabsDir = Root + "/Prefabs";
        private const string ArtDir = Root + "/Art";
        public const string EnemyLayerName = "Enemy";

        private static LevelConfig GetOrCreateLevelConfig()
        {
            var path = ConfigsDir + "/Level1.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            if (existing != null) return existing;
            Directory.CreateDirectory(ConfigsDir);
            var config = ScriptableObject.CreateInstance<LevelConfig>();
            AssetDatabase.CreateAsset(config, path);
            return config;
        }

        private static ConvoyModuleView CreateModulePrefab()
        {
            Directory.CreateDirectory(PrefabsDir);
            var layer = EnsureLayer(EnemyLayerName);

            var go = new GameObject("ConvoyModule") { layer = layer };
            var bodyGo = new GameObject("Body") { layer = layer };
            bodyGo.transform.SetParent(go.transform, false);
            var body = bodyGo.AddComponent<SpriteRenderer>();
            body.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Convoy/Standard/Standard_00.png");
            body.sortingOrder = 10;

            var markerGo = new GameObject("WeakMarker") { layer = layer };
            markerGo.transform.SetParent(go.transform, false);
            markerGo.transform.localPosition = new Vector3(0, 0.7f, 0);
            markerGo.transform.localScale = Vector3.one * 1.2f;
            var marker = markerGo.AddComponent<SpriteRenderer>();
            marker.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Markers/danger.png");
            marker.color = new Color(1f, 0.85f, 0.1f);
            marker.sortingOrder = 20;

            var hitbox = go.AddComponent<CircleCollider2D>();
            hitbox.radius = 0.4f;
            hitbox.isTrigger = true;

            var view = go.AddComponent<ConvoyModuleView>();
            SetRefs(view, ("body", body), ("hitbox", hitbox), ("weakMarker", markerGo));

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabsDir + "/ConvoyModule.prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<ConvoyModuleView>();
        }

        private static LevelDefinition CreateLevelDefinition()
        {
            var root = new GameObject("Level");
            var convoyRoot = new GameObject("Convoy");
            convoyRoot.transform.SetParent(root.transform, false);

            var reactor = CreateSprite("Reactor", root.transform, "/Reactor/active.png", new Vector2(0f, -6.6f), 2.6f, 5);
            var turret = new GameObject("TurretPivot").transform;
            turret.SetParent(root.transform, false);
            turret.localPosition = new Vector2(0f, -8.4f);
            CreateSprite("TurretSprite", turret, "/Turret/base.png", Vector2.zero, 2.2f, 30);

            var lineGo = new GameObject("RouteLine");
            lineGo.transform.SetParent(root.transform, false);
            var line = lineGo.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.widthMultiplier = 1.1f;
            line.numCornerVertices = 4;
            line.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            line.startColor = line.endColor = new Color(0.78f, 0.58f, 0.36f);
            line.sortingOrder = 1;

            var level = root.AddComponent<LevelDefinition>();
            var so = new SerializedObject(level);
            var points = so.FindProperty("pathPoints");
            Vector2[] route =
            {
                new Vector2(-3.8f, 10.8f), new Vector2(-3.8f, 7.5f), new Vector2(3.6f, 6.2f),
                new Vector2(3.6f, 3.2f), new Vector2(-3.6f, 1.8f), new Vector2(-3.6f, -1.2f),
                new Vector2(3.2f, -2.6f), new Vector2(2.6f, -5.2f), new Vector2(0f, -6.2f),
            };
            points.arraySize = route.Length;
            for (var i = 0; i < route.Length; i++) points.GetArrayElementAtIndex(i).vector2Value = route[i];
            so.FindProperty("turretPivot").objectReferenceValue = turret;
            so.FindProperty("reactor").objectReferenceValue = reactor;
            so.FindProperty("convoyRoot").objectReferenceValue = convoyRoot.transform;
            so.FindProperty("routeLine").objectReferenceValue = line;
            so.ApplyModifiedPropertiesWithoutUndo();
            level.ApplyRouteVisual(level.BuildPath());
            return level;
        }

        private static Transform CreateSprite(string name, Transform parent, string artPath, Vector2 pos, float scale, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + artPath);
            sr.sortingOrder = order;
            return go.transform;
        }

        private static int EnsureLayer(string layerName)
        {
            var existing = LayerMask.NameToLayer(layerName);
            if (existing >= 0) return existing;

            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            for (var i = 8; i < layers.arraySize; i++)
            {
                var prop = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(prop.stringValue)) continue;
                prop.stringValue = layerName;
                tagManager.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
            Debug.LogError("[RoboConvoy] No free user layer for " + layerName);
            return 0;
        }

        private static Projectile CreateProjectilePrefab()
        {
            Directory.CreateDirectory(PrefabsDir);
            var go = new GameObject("Projectile");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Progress/fill_amber.png");
            sr.sortingOrder = 40;
            if (sr.sprite != null)
            {
                var size = sr.sprite.bounds.size;
                go.transform.localScale = new Vector3(0.14f / Mathf.Max(size.x, 1e-4f), 0.36f / Mathf.Max(size.y, 1e-4f), 1f);
            }

            var trailGo = new GameObject("Trail");
            trailGo.transform.SetParent(go.transform, false);
            var trail = trailGo.AddComponent<TrailRenderer>();
            trail.time = 0.08f;
            trail.widthMultiplier = 0.12f;
            trail.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            trail.startColor = new Color(1f, 0.85f, 0.3f, 0.9f);
            trail.endColor = new Color(1f, 0.6f, 0.1f, 0f);
            trail.sortingOrder = 39;

            var projectile = go.AddComponent<Projectile>();
            SetRefs(projectile, ("trail", trail));
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabsDir + "/Projectile.prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<Projectile>();
        }

        private static TurretView CreateTurretView(Transform pivot)
        {
            var go = new GameObject("TurretView");
            go.transform.SetParent(pivot.parent, false);
            go.transform.position = pivot.position;

            var line = go.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.widthMultiplier = 0.06f;
            line.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            line.startColor = new Color(0.3f, 0.85f, 1f, 0.9f);
            line.endColor = new Color(0.3f, 0.85f, 1f, 0f);
            line.sortingOrder = 35;

            var cross = CreateSprite("Crosshair", go.transform, "/UI/Markers/crosshair.png", Vector2.zero, 1.6f, 50);

            var view = go.AddComponent<TurretView>();
            SetRefs(view, ("aimLine", line), ("crosshair", cross), ("recoilTarget", pivot.GetChild(0)));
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
