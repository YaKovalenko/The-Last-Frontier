using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace RoboConvoy.Editor
{
    /// <summary>Gameplay scene, prefabs, generated VFX textures/materials and directional sprite sets.</summary>
    public static partial class ProjectSetupTool
    {
        private const string ConfigsDir = Root + "/Configs";
        private const string PrefabsDir = Root + "/Prefabs";
        private const string VfxPrefabsDir = PrefabsDir + "/Vfx";
        private const string ArtDir = Root + "/Art";
        private const string GeneratedArtDir = ArtDir + "/Generated";
        private const string MaterialsDir = Root + "/Materials";
        public const string EnemyLayerName = "Enemy";

        // Sorting: world objects use order by height; these are fixed layers around them.
        private const int OrderGround = 0, OrderRoadBorder = 1, OrderRoad = 2, OrderProps = 3, OrderReactor = 5,
            OrderShadow = 500, OrderTurret = 2000, OrderProjectile = 2500, OrderVfx = 2600, OrderMarker = 3000, OrderAim = 3100;

        private static string CreateGameplayScene()
        {
            GenerateVfxTextures();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = CreateCamera();
            camera.gameObject.AddComponent<CameraFitter>();
            CreateEventSystem();
            var canvas = CreateCanvas();
            var safe = AddSafeArea(canvas);

            var hudView = CreateHud(safe);
            var placeholder = CreatePlaceholder(safe);

            var level = CreateLevelDefinition();
            CreateEnvironment(level.transform);
            var vfxRoot = new GameObject("Vfx").transform;

            var contextGo = new GameObject("SceneContext");
            var sceneContext = contextGo.AddComponent<SceneContext>();
            var installer = contextGo.AddComponent<GameplayInstaller>();
            SetRefs(installer,
                ("levelConfig", GetOrCreateLevelConfig()),
                ("levelDefinition", level),
                ("gameplayCamera", camera),
                ("modulePrefab", CreateModulePrefab()),
                ("projectilePrefab", CreateProjectilePrefab()),
                ("projectileRoot", new GameObject("Projectiles").transform),
                ("turretView", CreateTurretView(level.TurretPivot)),
                ("hudView", hudView),
                ("placeholderView", placeholder),
                ("hitVfx", CreateHitVfx()),
                ("explosionVfx", CreateExplosionVfx()),
                ("muzzleVfx", CreateMuzzleVfx()),
                ("pulseVfx", CreatePulseVfx()),
                ("vfxRoot", vfxRoot));
            sceneContext.Installers = new MonoInstaller[] { installer };

            var path = ScenesDir + "/" + SceneNames.Gameplay + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // ---------- UI ----------

        private static HudView CreateHud(RectTransform safe)
        {
            var hud = AddRect("Hud", safe, stretch: true);

            var bar = AddImage("TopBar", hud, Color.white, stretch: false, sprite: "Panels/panel_header.png");
            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.offsetMin = new Vector2(24, -170);
            bar.offsetMax = new Vector2(-24, -20);
            bar.GetComponent<Image>().raycastTarget = false;

            var level = AddText("Level", bar, "LEVEL 1", 46, Color.white);
            level.anchorMin = new Vector2(0f, 0f);
            level.anchorMax = new Vector2(0.3f, 1f);
            level.offsetMin = new Vector2(30, 0);
            level.offsetMax = Vector2.zero;

            var track = AddImage("ProgressTrack", bar, Color.white, stretch: false, sprite: "Progress/track_empty.png");
            track.anchorMin = new Vector2(0.32f, 0.3f);
            track.anchorMax = new Vector2(0.78f, 0.7f);
            track.offsetMin = track.offsetMax = Vector2.zero;
            track.GetComponent<Image>().raycastTarget = false;

            var fill = AddImage("ProgressFill", track, Color.white, stretch: true, sprite: "Progress/fill_red.png");
            var fillImage = fill.GetComponent<Image>();
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillAmount = 0f;
            fillImage.raycastTarget = false;

            var progress = AddText("ProgressLabel", track, "0 / 8", 40, Color.white);
            progress.anchorMin = Vector2.zero;
            progress.anchorMax = Vector2.one;
            progress.offsetMin = progress.offsetMax = Vector2.zero;

            var pause = AddImage("PauseButton", bar, Color.white, stretch: false, sprite: "Buttons/primary_small.png");
            pause.anchorMin = pause.anchorMax = new Vector2(1f, 0.5f);
            pause.pivot = new Vector2(1f, 0.5f);
            pause.anchoredPosition = new Vector2(-20, 0);
            pause.sizeDelta = new Vector2(120, 110);
            var pauseButton = pause.gameObject.AddComponent<Button>();
            var pauseIcon = AddImage("Icon", pause, Color.white, stretch: false, sprite: "Controls/icon_pause.png");
            Place(pauseIcon, new Vector2(0.5f, 0.5f), new Vector2(56, 56));
            pauseIcon.GetComponent<Image>().raycastTarget = false;

            var hint = AddImage("Hint", hud, new Color(1f, 1f, 1f, 0.9f), stretch: false, sprite: "Panels/panel_compact.png");
            hint.anchorMin = hint.anchorMax = new Vector2(0.5f, 0f);
            hint.pivot = new Vector2(0.5f, 0f);
            hint.anchoredPosition = new Vector2(0, 240);
            hint.sizeDelta = new Vector2(760, 130);
            hint.GetComponent<Image>().raycastTarget = false;
            var hintText = AddText("Text", hint, "Hold to shoot  ·  Drag to aim", 44, Navy);
            hintText.anchorMin = Vector2.zero;
            hintText.anchorMax = Vector2.one;
            hintText.offsetMin = hintText.offsetMax = Vector2.zero;

            var view = hud.gameObject.AddComponent<HudView>();
            SetRefs(view,
                ("levelLabel", level.GetComponent<TextMeshProUGUI>()),
                ("progressLabel", progress.GetComponent<TextMeshProUGUI>()),
                ("progressFill", fillImage),
                ("pause", pauseButton),
                ("hint", hint.gameObject));
            return view;
        }

        private static GameplayPlaceholderView CreatePlaceholder(RectTransform safe)
        {
            var root = AddRect("ResultPlaceholder", safe, stretch: true);
            var label = AddText("Status", root, string.Empty, 72, Navy);
            Place(label, new Vector2(0.5f, 0.62f), new Vector2(1000, 260));

            var retry = AddButton("RetryButton", root, "RETRY", "Buttons/primary_small.png", new Vector2(300, 110), 40);
            Place(retry.transform, new Vector2(0.3f, 0.06f), new Vector2(300, 110));
            var home = AddButton("HomeButton", root, "HOME", "Buttons/secondary_small.png", new Vector2(300, 110), 40);
            Place(home.transform, new Vector2(0.7f, 0.06f), new Vector2(300, 110));

            var view = root.gameObject.AddComponent<GameplayPlaceholderView>();
            SetRefs(view, ("status", label.GetComponent<TextMeshProUGUI>()), ("retry", retry), ("home", home));
            return view;
        }

        // ---------- config / sprite sets ----------

        private static LevelConfig GetOrCreateLevelConfig()
        {
            Directory.CreateDirectory(ConfigsDir);
            var path = ConfigsDir + "/Level1.asset";
            var config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<LevelConfig>();
                AssetDatabase.CreateAsset(config, path);
            }

            var so = new SerializedObject(config);
            AssignIfEmpty(so, "standardSprites", () => GetOrCreateSpriteSet("Standard"));
            AssignIfEmpty(so, "weakPointSprites", () => GetOrCreateSpriteSet("WeakPoint"));
            so.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }

        private static void AssignIfEmpty(SerializedObject so, string field, System.Func<Object> create)
        {
            var prop = so.FindProperty(field);
            if (prop.objectReferenceValue == null) prop.objectReferenceValue = create();
        }

        /// <summary>
        /// Art Pack v0.2 frame order (checked visually on the 4x4 sheets): 00 faces the camera (down),
        /// 04 left, 08 away (up), 12 right — clockwise on screen, i.e. canonical order with a 180° offset.
        /// </summary>
        private static DirectionalSpriteSet GetOrCreateSpriteSet(string kind)
        {
            var path = $"{ConfigsDir}/{kind}_Directions.asset";
            var set = AssetDatabase.LoadAssetAtPath<DirectionalSpriteSet>(path);
            if (set != null) return set;

            set = ScriptableObject.CreateInstance<DirectionalSpriteSet>();
            AssetDatabase.CreateAsset(set, path);
            var so = new SerializedObject(set);
            var frames = so.FindProperty("frames");
            frames.arraySize = DirectionalFrame.Count;
            for (var i = 0; i < DirectionalFrame.Count; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/Convoy/{kind}/{kind}_{i:00}.png");
                if (sprite == null) Debug.LogWarning($"[RoboConvoy] Missing frame {kind}_{i:00}");
                frames.GetArrayElementAtIndex(i).objectReferenceValue = sprite;
            }
            so.FindProperty("angleOffset").floatValue = 180f;
            so.FindProperty("clockwise").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            return set;
        }

        // ---------- generated textures / materials ----------

        private static void GenerateVfxTextures()
        {
            Directory.CreateDirectory(GeneratedArtDir);
            WriteTexture("soft_circle", 64, (d) => Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d));
            WriteTexture("ring", 128, (d) => Mathf.Clamp01(1f - Mathf.Abs(d - 0.85f) / 0.12f));
            AssetDatabase.ImportAsset(GeneratedArtDir, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }

        private static void WriteTexture(string name, int size, System.Func<float, float> alphaByRadius)
        {
            var path = $"{GeneratedArtDir}/{name}.png";
            if (File.Exists(path)) return;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var c = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alphaByRadius(d)));
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static Sprite GeneratedSprite(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{GeneratedArtDir}/{name}.png");

        private static Material ParticleMaterial(string name, string texturePath)
        {
            Directory.CreateDirectory(MaterialsDir);
            var path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Sprites/Default"))
            {
                mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath),
            };
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static Material SpriteMaterial => AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

        // ---------- prefabs ----------

        private static ConvoyModuleView CreateModulePrefab()
        {
            Directory.CreateDirectory(PrefabsDir);
            var layer = EnsureLayer(EnemyLayerName);

            var go = new GameObject("ConvoyModule") { layer = layer };

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(go.transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.36f, 0f);
            shadowGo.transform.localScale = new Vector3(3f, 1.1f, 1f); // soft_circle is 64px @256ppu = 0.25u
            var shadow = shadowGo.AddComponent<SpriteRenderer>();
            shadow.sprite = GeneratedSprite("soft_circle");
            shadow.color = new Color(0.15f, 0.1f, 0.05f, 0.35f);
            shadow.sortingOrder = OrderShadow;

            var bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(go.transform, false);
            bodyGo.transform.localScale = Vector3.one * 0.9f;
            var bodyRenderer = bodyGo.AddComponent<SpriteRenderer>();
            bodyRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Convoy/Standard/Standard_00.png");
            var body = bodyGo.AddComponent<DirectionalSpriteView>();
            SetRefs(body, ("target", bodyRenderer));

            // Weak point marker: lightning icon in a yellow ring above the robot, readable from any facing.
            var markerGo = new GameObject("WeakMarker");
            markerGo.transform.SetParent(go.transform, false);
            markerGo.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            var ring = markerGo.AddComponent<SpriteRenderer>();
            ring.sprite = GeneratedSprite("ring");
            ring.color = new Color(1f, 0.85f, 0.1f);
            ring.sortingOrder = OrderMarker;
            markerGo.transform.localScale = Vector3.one * 0.9f; // ring is 128px @256ppu = 0.5u
            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(markerGo.transform, false);
            var icon = iconGo.AddComponent<SpriteRenderer>();
            icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Icons/energy.png");
            icon.sortingOrder = OrderMarker + 1;
            if (icon.sprite != null) iconGo.transform.localScale = Vector3.one * (0.35f / Mathf.Max(icon.sprite.bounds.size.x, 1e-3f));

            var hitbox = go.AddComponent<CircleCollider2D>();
            hitbox.radius = 0.38f;
            hitbox.isTrigger = true;

            var view = go.AddComponent<ConvoyModuleView>();
            SetRefs(view, ("body", body), ("shadow", shadow), ("hitbox", hitbox), ("weakMarker", markerGo.transform));

            return SavePrefab<ConvoyModuleView>(go, PrefabsDir + "/ConvoyModule.prefab");
        }

        private static Projectile CreateProjectilePrefab()
        {
            var go = new GameObject("Projectile");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GeneratedSprite("soft_circle");
            sr.color = new Color(1f, 0.9f, 0.4f);
            sr.sortingOrder = OrderProjectile;
            go.transform.localScale = new Vector3(0.7f, 1.4f, 1f);

            var trailGo = new GameObject("Trail");
            trailGo.transform.SetParent(go.transform, false);
            var trail = trailGo.AddComponent<TrailRenderer>();
            trail.time = 0.08f;
            trail.widthMultiplier = 0.14f;
            trail.sharedMaterial = SpriteMaterial;
            trail.startColor = new Color(1f, 0.85f, 0.3f, 0.9f);
            trail.endColor = new Color(1f, 0.55f, 0.1f, 0f);
            trail.sortingOrder = OrderProjectile - 1;

            var projectile = go.AddComponent<Projectile>();
            SetRefs(projectile, ("trail", trail));
            return SavePrefab<Projectile>(go, PrefabsDir + "/Projectile.prefab");
        }

        private static TurretView CreateTurretView(Transform pivot)
        {
            var go = new GameObject("TurretView");
            go.transform.SetParent(pivot.parent, false);
            go.transform.position = pivot.position;

            var line = go.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.widthMultiplier = 0.07f;
            line.sharedMaterial = SpriteMaterial;
            line.startColor = new Color(0.3f, 0.85f, 1f, 0.9f);
            line.endColor = new Color(0.3f, 0.85f, 1f, 0f);
            line.sortingOrder = OrderAim;

            var cross = CreateSprite("Crosshair", go.transform, "/UI/Markers/crosshair.png", Vector2.zero, 1.6f, OrderAim + 1);

            var view = go.AddComponent<TurretView>();
            SetRefs(view, ("aimLine", line), ("crosshair", cross), ("recoilTarget", pivot.GetChild(0)));
            return view;
        }

        // ---------- VFX ----------

        private static VfxBurst CreateHitVfx()
        {
            var go = new GameObject("Vfx_Hit");
            var soft = ParticleMaterial("Vfx_Soft", GeneratedArtDir + "/soft_circle.png");
            var sparks = Particles(go.transform, "Sparks", soft, 8, 0.12f, 0.25f, 2f, 5f, 0.08f, 0.16f,
                new Color(1f, 0.95f, 0.6f), new Color(1f, 0.5f, 0.1f), 0f);
            var flash = Particles(go.transform, "Flash", soft, 1, 0.08f, 0.08f, 0f, 0f, 0.6f, 0.6f,
                new Color(1f, 1f, 0.85f), new Color(1f, 0.7f, 0.3f), 0f);
            return SaveBurst(go, "Vfx_Hit", sparks, flash);
        }

        private static VfxBurst CreateExplosionVfx()
        {
            var go = new GameObject("Vfx_Explosion");
            var soft = ParticleMaterial("Vfx_Soft", GeneratedArtDir + "/soft_circle.png");
            var flash = Particles(go.transform, "Flash", soft, 1, 0.18f, 0.18f, 0f, 0f, 2.2f, 2.2f,
                new Color(1f, 0.95f, 0.7f), new Color(1f, 0.45f, 0.1f), 0f);
            var fire = Particles(go.transform, "Fire", soft, 14, 0.3f, 0.6f, 1f, 3f, 0.4f, 0.8f,
                new Color(1f, 0.75f, 0.25f), new Color(0.35f, 0.3f, 0.3f), 0f);
            var debrisA = Particles(go.transform, "DebrisA", ParticleMaterial("Vfx_DebrisA", ArtDir + "/Convoy/Debris/debris_00.png"),
                4, 0.5f, 0.8f, 3f, 6f, 0.25f, 0.4f, Color.white, Color.white, 6f);
            var debrisB = Particles(go.transform, "DebrisB", ParticleMaterial("Vfx_DebrisB", ArtDir + "/Convoy/Debris/debris_06.png"),
                4, 0.5f, 0.8f, 3f, 6f, 0.2f, 0.35f, Color.white, Color.white, 6f);
            return SaveBurst(go, "Vfx_Explosion", flash, fire, debrisA, debrisB);
        }

        private static VfxBurst CreateMuzzleVfx()
        {
            var go = new GameObject("Vfx_Muzzle");
            var soft = ParticleMaterial("Vfx_Soft", GeneratedArtDir + "/soft_circle.png");
            var flash = Particles(go.transform, "Flash", soft, 1, 0.06f, 0.06f, 0f, 0f, 0.55f, 0.55f,
                new Color(0.7f, 0.95f, 1f), new Color(0.3f, 0.7f, 1f), 0f);
            return SaveBurst(go, "Vfx_Muzzle", flash);
        }

        private static VfxPulse CreatePulseVfx()
        {
            Directory.CreateDirectory(VfxPrefabsDir);
            var go = new GameObject("Vfx_WeakPulse");
            var ringGo = new GameObject("Ring");
            ringGo.transform.SetParent(go.transform, false);
            var ring = ringGo.AddComponent<SpriteRenderer>();
            ring.sprite = GeneratedSprite("ring");
            ring.color = new Color(0.4f, 0.95f, 1f, 1f);
            ring.sortingOrder = OrderVfx + 5;

            var zaps = new LineRenderer[VfxPulse.MaxTargets];
            for (var i = 0; i < zaps.Length; i++)
            {
                var zapGo = new GameObject("Zap" + i);
                zapGo.transform.SetParent(go.transform, false);
                var line = zapGo.AddComponent<LineRenderer>();
                line.useWorldSpace = true;
                line.widthMultiplier = 0.09f;
                line.sharedMaterial = SpriteMaterial;
                line.startColor = line.endColor = new Color(0.55f, 1f, 1f, 1f);
                line.sortingOrder = OrderVfx + 6;
                zaps[i] = line;
            }

            var pulse = go.AddComponent<VfxPulse>();
            var so = new SerializedObject(pulse);
            so.FindProperty("ring").objectReferenceValue = ring;
            var zapProp = so.FindProperty("zaps");
            zapProp.arraySize = zaps.Length;
            for (var i = 0; i < zaps.Length; i++) zapProp.GetArrayElementAtIndex(i).objectReferenceValue = zaps[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab<VfxPulse>(go, VfxPrefabsDir + "/Vfx_WeakPulse.prefab");
        }

        private static ParticleSystem Particles(Transform parent, string name, Material material, int count,
            float lifeMin, float lifeMax, float speedMin, float speedMax, float sizeMin, float sizeMax,
            Color start, Color end, float gravity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = lifeMax;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.1f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(start, 0f), new GradientColorKey(end, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = gradient;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = OrderVfx;
            return ps;
        }

        private static VfxBurst SaveBurst(GameObject go, string name, params ParticleSystem[] systems)
        {
            Directory.CreateDirectory(VfxPrefabsDir);
            var burst = go.AddComponent<VfxBurst>();
            var so = new SerializedObject(burst);
            var prop = so.FindProperty("systems");
            prop.arraySize = systems.Length;
            for (var i = 0; i < systems.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = systems[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab<VfxBurst>(go, $"{VfxPrefabsDir}/{name}.prefab");
        }

        private static T SavePrefab<T>(GameObject go, string path) where T : Component
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<T>();
        }

        // ---------- level ----------

        private static LevelDefinition CreateLevelDefinition()
        {
            var root = new GameObject("Level");
            var convoyRoot = new GameObject("Convoy");
            convoyRoot.transform.SetParent(root.transform, false);

            var reactor = CreateSprite("Reactor", root.transform, "/Reactor/active.png", new Vector2(0f, -6.8f), 2.6f, OrderReactor);
            var turret = new GameObject("TurretPivot").transform;
            turret.SetParent(root.transform, false);
            turret.localPosition = new Vector2(0f, -8.6f);
            CreateSprite("TurretSprite", turret, "/Turret/base.png", Vector2.zero, 2.2f, OrderTurret);

            // Road: same sampled polyline as movement, border + surface.
            var border = RoadLine(root.transform, "RoadBorder", 1.45f, new Color(0.55f, 0.36f, 0.2f), OrderRoadBorder);
            var road = RoadLine(root.transform, "Road", 1.15f, new Color(0.86f, 0.68f, 0.45f), OrderRoad);

            var level = root.AddComponent<LevelDefinition>();
            var so = new SerializedObject(level);
            var points = so.FindProperty("pathPoints");
            Vector2[] route =
            {
                new Vector2(-3.8f, 11.2f), new Vector2(-3.8f, 7.6f), new Vector2(3.6f, 6.2f),
                new Vector2(3.6f, 3.2f), new Vector2(-3.6f, 1.8f), new Vector2(-3.6f, -1.2f),
                new Vector2(3.2f, -2.6f), new Vector2(2.6f, -5.3f), new Vector2(0f, -6.4f),
            };
            points.arraySize = route.Length;
            for (var i = 0; i < route.Length; i++) points.GetArrayElementAtIndex(i).vector2Value = route[i];
            so.FindProperty("turretPivot").objectReferenceValue = turret;
            so.FindProperty("reactor").objectReferenceValue = reactor;
            so.FindProperty("convoyRoot").objectReferenceValue = convoyRoot.transform;
            var lines = so.FindProperty("routeLines");
            lines.arraySize = 2;
            lines.GetArrayElementAtIndex(0).objectReferenceValue = border;
            lines.GetArrayElementAtIndex(1).objectReferenceValue = road;
            so.ApplyModifiedPropertiesWithoutUndo();
            level.ApplyRouteVisual(level.BuildPath());
            return level;
        }

        private static LineRenderer RoadLine(Transform parent, string name, float width, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.widthMultiplier = width;
            line.numCornerVertices = 6;
            line.numCapVertices = 6;
            line.sharedMaterial = SpriteMaterial;
            line.startColor = line.endColor = color;
            line.sortingOrder = order;
            return line;
        }

        /// <summary>Decorative props placed off the road. Purely visual, no colliders.</summary>
        private static void CreateEnvironment(Transform level)
        {
            var env = new GameObject("Environment").transform;
            env.SetParent(level, false);
            (string art, Vector2 pos, float scale)[] props =
            {
                ("/Environment/Cliffs/cliff.png", new Vector2(4.3f, 9.4f), 1.6f),
                ("/Environment/Cliffs/pillar.png", new Vector2(-1.4f, 4.6f), 1.3f),
                ("/Environment/Cliffs/stack.png", new Vector2(4.5f, -0.1f), 1.3f),
                ("/Environment/Cliffs/steps.png", new Vector2(-4.4f, -4.8f), 1.4f),
                ("/Environment/Structures/antenna.png", new Vector2(1.2f, 0.1f), 1.4f),
                ("/Environment/Props/barrel_red.png", new Vector2(-1.6f, -4.2f), 0.9f),
                ("/Environment/Props/barrel_yellow.png", new Vector2(-1.1f, -4.6f), 0.9f),
                ("/Environment/Props/crate_metal.png", new Vector2(2.2f, 4.2f), 1f),
                ("/Environment/Props/power_box.png", new Vector2(1.6f, -7.2f), 1f),
            };
            foreach (var (art, pos, scale) in props)
                CreateSprite(Path.GetFileNameWithoutExtension(art), env, art, pos, scale, OrderProps);
        }

        private static Transform CreateSprite(string name, Transform parent, string artPath, Vector2 pos, float scale, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + artPath);
            if (sr.sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {ArtDir}{artPath}");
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
    }
}
