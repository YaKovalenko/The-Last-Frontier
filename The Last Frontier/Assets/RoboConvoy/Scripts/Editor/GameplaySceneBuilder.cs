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
        private const int OrderGround = 0, OrderRoad = 1, OrderReactor = 5, OrderShadow = 500, OrderTurret = 2000, OrderProjectile = 1900, OrderVfx = 2600, OrderMarker = 3000, OrderAim = 1950;

        private static string CreateGameplayScene()
        {
            GenerateVfxTextures();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = CreateCamera();
            camera.backgroundColor = new Color(0.96f, 0.56f, 0.26f); // desert ground around the 9:16 world art
            var fitter = new SerializedObject(camera.gameObject.AddComponent<CameraFitter>());
            fitter.FindProperty("halfExtents").vector2Value = new Vector2(RefWidth * 0.5f / PixelsPerUnit, RefHeight * 0.5f / PixelsPerUnit);
            fitter.ApplyModifiedPropertiesWithoutUndo();
            CreateEventSystem();
            var canvas = CreateCanvas();

            var vignette = AddImage("DangerVignette", canvas, new Color(1f, 0f, 0f, 0f), stretch: true).GetComponent<Image>();
            vignette.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave2/danger_vignette.png") ?? GeneratedSprite("vignette");
            vignette.raycastTarget = false;
            var hudView = CreateHud(canvas);
            var upgradeCards = CreateUpgradeBar(canvas);
            PinChildren((RectTransform)hudView.transform, top: true);
            PinChildren((RectTransform)upgradeCards[0].transform.parent, top: false);
            // Banner: ribbon + text under one root that scales around the ribbon centre (y = 390 ref px).
            var banner = AddRect("Banner", canvas, stretch: true);
            banner.pivot = new Vector2(0.5f, 1f - 390f / RefHeight);
            var ribbon = AddRect("Ribbon", banner, stretch: false);
            PlaceRef(ribbon, 40, 300, 1040, 480);
            var ribbonImage = ribbon.gameObject.AddComponent<Image>();
            ribbonImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave2/banner_ribbon.png");
            ribbonImage.raycastTarget = false;
            var bannerLabel = AddRefText("Text", banner, "DEFEND THE REACTOR!", 64, Color.white, 150, 335, 930, 435, new Color(0.42f, 0.1f, 0.03f), 0.3f);
            bannerLabel.GetComponent<TextMeshProUGUI>().enableAutoSizing = true;
            bannerLabel.GetComponent<TextMeshProUGUI>().fontSizeMax = 64;
            banner.gameObject.SetActive(false);
            var ftue = CreateFtue(canvas);
            var pauseView = CreatePausePanel(canvas);
            var resultView = CreateResultPanel(canvas);
            var settingsView = CreateSettingsPanel(canvas); // last: drawn over pause and result

            var catalog = GetOrCreateCatalog();
            var levelRoot = new GameObject("LevelRoot").transform;
            var vfxRoot = new GameObject("Vfx").transform;

            var contextGo = new GameObject("SceneContext");
            var sceneContext = contextGo.AddComponent<SceneContext>();
            var installer = contextGo.AddComponent<GameplayInstaller>();
            SetRefs(installer,
                ("levelCatalog", catalog),
                ("levelRoot", levelRoot),
                ("gameplayCamera", camera),
                ("modulePrefab", CreateModulePrefab()),
                ("projectilePrefab", CreateProjectilePrefab()),
                ("projectileRoot", new GameObject("Projectiles").transform),
                ("hudView", hudView),
                ("pauseView", pauseView),
                ("resultView", resultView),
                ("settingsPanelView", settingsView),
                ("hitVfx", CreateHitVfx()),
                ("explosionVfx", CreateExplosionVfx()),
                ("muzzleVfx", CreateMuzzleVfx()),
                ("pulseVfx", CreatePulseVfx()),
                ("vfxRoot", vfxRoot));
            SetArray(installer, "upgradeCards", upgradeCards);
            var feel = new GameObject("Feel").AddComponent<FeelDirector>();
            SetRefs(feel,
                ("shake", camera.gameObject.AddComponent<CameraShake>()),
                ("numberPrefab", CreateFloatingNumberPrefab()),
                ("banner", banner),
                ("bannerText", bannerLabel.GetComponent<TextMeshProUGUI>()),
                ("dangerVignette", vignette));
            SetRefs(feel,
                ("wreckStandard", AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave2/wreck_standard.png")),
                ("wreckWeak", AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave2/wreck_weak.png")),
                ("rocketSprite", AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave5/rocket_00.png")),
                ("coinPop", AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave5/coin_pop.png")),
                ("shieldCap", AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave5/shield_cap.png")),
                ("boltMaterial", ParticleMaterial("TeslaBolt", ArtDir + "/VFX/Wave5/tesla_bolt.png")));
            var boom = new Sprite[6];
            for (var i = 0; i < 6; i++) boom[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/VFX/Wave5/rocket_explosion_{i:00}.png");
            SetArray(feel, "rocketExplosion", boom);
            Sprite[] Frames(string prefix, int n)
            {
                var r = new Sprite[n];
                for (var i = 0; i < n; i++) r[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/VFX/Wave2/{prefix}_{i:00}.png");
                return r;
            }
            SetArray(feel, "chargeFrames", Frames("turret_charge", 4));
            SetArray(feel, "reactorHitFrames", Frames("reactor_hit", 4));
            SetArray(feel, "scorches",
                AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave2/scorch_01.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave2/scorch_02.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Wave2/scorch_03.png"));
            sceneContext.Installers = new MonoInstaller[] { installer };

            var path = ScenesDir + "/" + SceneNames.Gameplay + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // ---------- UI ----------

        /// <summary>Gameplay HUD from Approved_Portrait_Concept: gear, LEVEL pill (baked), robot progress bar, pause.</summary>
        private static HudView CreateHud(RectTransform canvas)
        {
            var hud = AddRect("Hud", canvas, stretch: true);

            // Layout of the HUD mock-up: pause | top bar (WAVE n/N, kills track, skull, coins) | settings; reactor HP under it.
            const string W5 = "/UI/Wave5/";
            var pause = AddPicButton("PauseButton", hud, "btn_pause.png", 14, 22, 134, 136);
            var settings = AddPicButton("SettingsButton", hud, "btn_settings.png", 946, 22, 1066, 136);

            AddArt("TopBar", hud, W5 + "hud_topbar.png", 140, 14, 940, 146);
            var wave = AddRefText("WaveLabel", hud, "WAVE 1/3", 36, Cream, 182, 50, 396, 108, Ink, 0.28f);
            // Wave track: one dot per wave before the last, then the skull (final wave), laid out by a layout group.
            var track = AddRect("WaveTrack", hud, stretch: false);
            PlaceRef(track, 400, 44, 744, 112);
            var line = AddImage("Line", track, new Color(0.05f, 0.06f, 0.1f, 0.9f), stretch: false);
            line.anchorMin = new Vector2(0.04f, 0.46f);
            line.anchorMax = new Vector2(0.9f, 0.54f);
            line.offsetMin = line.offsetMax = Vector2.zero;
            line.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var layout = track.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 22f;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            var dotEmpty = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + W5 + "hud_wave_dot_empty.png");
            var dotDone = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + W5 + "hud_wave_dot_done.png");
            var dots = new Image[6];
            for (var i = 0; i < dots.Length; i++)
            {
                var d = AddRect($"Dot{i}", track, stretch: false);
                d.sizeDelta = new Vector2(34, 34);
                dots[i] = d.gameObject.AddComponent<Image>();
                dots[i].sprite = dotEmpty;
                dots[i].raycastTarget = false;
            }
            var skull = AddRect("Skull", track, stretch: false);
            skull.sizeDelta = new Vector2(100, 66);
            var skullImage = skull.gameObject.AddComponent<Image>();
            skullImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + W5 + "hud_wave_skull.png");
            skullImage.preserveAspect = true;
            skullImage.raycastTarget = false;
            AddArt("Coin", hud, W5 + "icon_coin.png", 752, 48, 812, 108);
            var coins = AddRefText("CoinsLabel", hud, "100", 34, Cream, 818, 46, 914, 110, Ink, 0.3f);
            coins.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Left;

            AddArt("ReactorBar", hud, W5 + "hud_hp_track.png", 330, 150, 790, 211);
            var reactorFill = AddArt("ReactorFill", hud, W5 + "hud_hp_fill.png", 352, 164, 768, 196);
            var rf = reactorFill.GetComponent<Image>();
            rf.preserveAspect = false;
            rf.type = Image.Type.Filled;
            rf.fillMethod = Image.FillMethod.Horizontal;
            rf.fillAmount = 1f;
            AddArt("ReactorIcon", hud, "/UI/Wave4/icon_reactor.png", 258, 128, 366, 230);
            var reactorRoot = AddRect("ReactorText", hud, stretch: false);
            PlaceRef(reactorRoot, 352, 156, 768, 204);
            var reactorLabel = AddRefText("ReactorLabel", reactorRoot, "1000 / 1000", 30, Color.white, 352, 158, 768, 202, Ink, 0.3f);

            var view = hud.gameObject.AddComponent<HudView>();
            SetArray(view, "waveDots", dots);
            SetRefs(view,
                ("waveLabel", wave.GetComponent<TextMeshProUGUI>()),
                ("dotDone", dotDone),
                ("dotEmpty", dotEmpty),
                ("waveSkull", skull.gameObject),
                ("coinsLabel", coins.GetComponent<TextMeshProUGUI>()),
                ("reactorFill", rf),
                ("reactorLabel", reactorLabel.GetComponent<TextMeshProUGUI>()),
                ("pause", pause),
                ("settings", settings));
            return view;
        }

        private static RectTransform AddArt(string name, Transform parent, string path, float x0, float y0, float x1, float y1)
        {
            var rt = AddRect(name, parent, stretch: false);
            PlaceRef(rt, x0, y0, x1, y1);
            if (parent is RectTransform prt && prt.anchorMin == prt.anchorMax) Rebase(rt, prt);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + path);
            img.preserveAspect = true;
            img.raycastTarget = false;
            if (img.sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {path}");
            return rt;
        }

        /// <summary>
        /// Adaptive layout: the HUD sticks to the top edge and the upgrade bar to the bottom edge of the safe area
        /// (notches, rounded corners), whatever the phone aspect; the 1080x1920 positions are converted to edge anchors.
        /// </summary>
        private static void PinChildren(RectTransform root, bool top)
        {
            root.gameObject.AddComponent<SafeAreaFitter>();
            foreach (Transform c in root)
            {
                var rt = (RectTransform)c;
                if (rt.anchorMin != rt.anchorMax) continue;
                var y = top ? 1f : 0f;
                var p = rt.anchoredPosition;
                p.y += RefHeight * (rt.anchorMin.y - y);
                rt.anchorMin = rt.anchorMax = new Vector2(rt.anchorMin.x, y);
                rt.anchoredPosition = p;
            }
        }

        /// <summary>Bottom bar with the four upgrade cards (mock-up: cannon, rocket, tesla, shield/repair).</summary>
        private static UpgradeCardView[] CreateUpgradeBar(RectTransform canvas)
        {
            const string W5 = "/UI/Wave5/";
            var bar = AddRect("UpgradeBar", canvas, stretch: true);
            AddArt("Panel", bar, W5 + "upgrade_bar_panel.png", 16, 1636, 1064, 1908);
            var normal = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + W5 + "upgrade_card.png");
            var disabled = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + W5 + "upgrade_card_disabled.png");
            var defs = new (UpgradeKind kind, string icon)[]
            {
                (UpgradeKind.Cannon, "upgrade_icon_cannon.png"),
                (UpgradeKind.Rocket, "upgrade_icon_rocket.png"),
                (UpgradeKind.Tesla, "upgrade_icon_tesla.png"),
                (UpgradeKind.Repair, "upgrade_icon_shield.png"),
            };
            var cards = new UpgradeCardView[defs.Length];
            for (var i = 0; i < defs.Length; i++)
            {
                // card art is 429x527; 196x241 keeps the aspect
                float x0 = 84 + i * 234, x1 = x0 + 196, y0 = 1660, y1 = y0 + 241;
                var rt = AddRect(defs[i].kind + "Card", bar, stretch: false);
                PlaceRef(rt, x0, y0, x1, y1);
                var glow = AddArt("Ready", rt, W5 + "upgrade_card_ready.png", x0 - 8, y0 - 8, x1 + 8, y1 + 8);
                var frame = rt.gameObject.AddComponent<Image>();
                frame.sprite = normal;
                frame.preserveAspect = true;
                var button = rt.gameObject.AddComponent<Button>();
                button.targetGraphic = frame;
                var colors = button.colors;
                colors.disabledColor = Color.white;
                button.colors = colors;
                rt.gameObject.AddComponent<PressScale>();
                UiSound.Add(rt.gameObject, "");
                AddArt("Icon", rt, W5 + defs[i].icon, x0 + 34, y0 + 26, x1 - 34, y0 + 140);
                var lvl = AddRefText("Level", rt, "Lv.1", 28, Cream, x0 + 30, y0 + 118, x1 - 30, y0 + 150, Ink, 0.3f);
                AddArt("Coin", rt, W5 + "icon_coin.png", x0 + 34, y0 + 168, x0 + 70, y0 + 204);
                var cost = AddRefText("Cost", rt, "120", 30, new Color(1f, 0.85f, 0.3f), x0 + 74, y0 + 166, x1 - 26, y0 + 206, Ink, 0.3f);
                var card = rt.gameObject.AddComponent<UpgradeCardView>();
                var group = rt.gameObject.AddComponent<CanvasGroup>();
                SetRefs(card, ("button", button), ("levelLabel", lvl.GetComponent<TextMeshProUGUI>()),
                    ("costLabel", cost.GetComponent<TextMeshProUGUI>()), ("group", group), ("highlight", glow.gameObject),
                    ("frame", frame), ("frameNormal", normal), ("frameDisabled", disabled));
                var so = new SerializedObject(card);
                so.FindProperty("kind").enumValueIndex = (int)defs[i].kind;
                so.ApplyModifiedPropertiesWithoutUndo();
                cards[i] = card;
            }
            return cards;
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
            so.FindProperty("standardSprites").objectReferenceValue = GetOrCreateSpriteSet("Standard");
            so.FindProperty("weakPointSprites").objectReferenceValue = GetOrCreateSpriteSet("WeakPoint");
            so.FindProperty("moduleSpacing").floatValue = 1.45f; // robots ~125 ref px with a small gap
            // tuned with the QA capture stats: ~10 s of pure fire vs ~35 s until the leader arrives
            var travel = so.FindProperty("leaderTravelTime");
            if (Mathf.Approximately(travel.floatValue, 50f)) travel.floatValue = 34f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }

        /// <summary>
        /// Art Pack v0.2 frame order (checked visually on the 4x4 sheets): 00 faces the camera (down),
        /// 04 left, 08 away (up), 12 right — clockwise on screen, i.e. canonical order with a 180° offset.
        /// </summary>
        private static DirectionalSpriteSet GetOrCreateSpriteSet(string kind, string folder = null)
        {
            var path = $"{ConfigsDir}/{kind}_Directions.asset";
            // Frames are re-linked on every run: re-imported art can change sprite sub-asset ids.
            var set = AssetDatabase.LoadAssetAtPath<DirectionalSpriteSet>(path);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<DirectionalSpriteSet>();
                AssetDatabase.CreateAsset(set, path);
            }
            var so = new SerializedObject(set);
            var frames = so.FindProperty("frames");
            frames.arraySize = DirectionalFrame.Count;
            for (var i = 0; i < DirectionalFrame.Count; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{folder ?? ArtDir + "/Convoy/" + kind}/{kind}_{i:00}.png");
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
            WriteTexture("white", 8, (d) => 1f);
            WriteTexture("vignette", 256, (d) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.15f, d)));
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
            shadowGo.transform.localPosition = new Vector3(0f, -0.6f, 0f);
            shadowGo.transform.localScale = new Vector3(5.2f, 1.8f, 1f); // soft_circle is 64px @256ppu = 0.25u
            var shadow = shadowGo.AddComponent<SpriteRenderer>();
            shadow.sprite = GeneratedSprite("soft_circle");
            shadow.color = new Color(0.15f, 0.1f, 0.05f, 0.35f);
            shadow.sortingOrder = OrderShadow;

            var bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(go.transform, false);
            bodyGo.transform.localScale = Vector3.one * 2.2f; // 256 px cell at 256 PPU, robot ~57% of the cell => ~125 ref px
            bodyGo.transform.localPosition = new Vector3(0f, -0.14f, 0f); // robot art sits high in its cell: centre the body on the road line
            var bodyRenderer = bodyGo.AddComponent<SpriteRenderer>();
            bodyRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Convoy/Standard/Standard_00.png");
            var body = bodyGo.AddComponent<DirectionalSpriteView>();
            SetRefs(body, ("target", bodyRenderer));

            // Weak point marker: yellow target brackets around the robot, as in Approved_Portrait_Concept.
            var markerGo = new GameObject("WeakMarker");
            markerGo.transform.SetParent(go.transform, false);
            markerGo.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            var brackets = markerGo.AddComponent<SpriteRenderer>();
            brackets.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Markers/weak_brackets.png");
            brackets.sortingOrder = OrderMarker;
            if (brackets.sprite != null) markerGo.transform.localScale = Vector3.one * (175f / PixelsPerUnit / brackets.sprite.bounds.size.x);

            var hitbox = go.AddComponent<CircleCollider2D>();
            hitbox.radius = 0.7f;
            hitbox.isTrigger = true;

            var (hpRoot, hpFill) = CreateHealthBar(go.transform);

            var view = go.AddComponent<ConvoyModuleView>();
            SetRefs(view, ("body", body), ("shadow", shadow), ("hitbox", hitbox), ("weakMarker", markerGo.transform));
            SetRefs(view, ("hpRoot", hpRoot), ("hpFill", hpFill));

            return SavePrefab<ConvoyModuleView>(go, PrefabsDir + "/ConvoyModule.prefab");
        }

        [MenuItem("RoboConvoy/Reset FTUE (show tutorial again)")]
        public static void ResetFtue()
        {
            PlayerPrefs.DeleteKey(FtueDirector.DoneKey);
            Debug.Log("[RoboConvoy] FTUE will show on the next Play.");
        }

        /// <summary>FTUE overlay: dim, pulsing focus ring, tapping hand and a tooltip. Logic in FtueDirector.</summary>
        private static FtueDirector CreateFtue(RectTransform canvas)
        {
            var root = AddRect("Ftue", canvas, stretch: true);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false; // never steals the hold from the turret
            group.interactable = false;
            var dim = AddImage("Dim", root, new Color(0.02f, 0.03f, 0.08f, 0.5f), stretch: true).GetComponent<Image>();
            dim.raycastTarget = false;

            var ring = AddRect("FocusRing", root, stretch: false);
            ring.sizeDelta = new Vector2(240f, 240f);
            var ringImage = ring.gameObject.AddComponent<Image>();
            ringImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave3/ftue_focus_ring.png") ?? GeneratedSprite("ring");
            ringImage.color = new Color(1f, 0.85f, 0.25f, 0.95f);
            ringImage.raycastTarget = false;

            var tip = AddRect("Tip", root, stretch: false);
            tip.sizeDelta = new Vector2(820f, 230f);
            var tipImage = tip.gameObject.AddComponent<Image>();
            var tipArt = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave3/ftue_tooltip.png");
            tipImage.sprite = tipArt;
            tipImage.type = tipArt != null ? Image.Type.Sliced : Image.Type.Simple;
            var iconRt = AddRect("Icon", tip, stretch: false);
            iconRt.anchorMin = iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.sizeDelta = new Vector2(130f, 130f);
            iconRt.anchoredPosition = new Vector2(100f, 0f);
            var iconImage = iconRt.gameObject.AddComponent<Image>();
            iconImage.raycastTarget = false;
            iconImage.preserveAspect = true;
            tipImage.color = tipArt != null ? Color.white : new Color(0.08f, 0.11f, 0.22f, 0.92f);
            tipImage.raycastTarget = false;
            var text = AddText("Text", tip, "", 50, Color.white);
            text.anchorMin = Vector2.zero;
            text.anchorMax = Vector2.one;
            text.offsetMin = new Vector2(180f, 20f);
            text.offsetMax = new Vector2(-40f, -20f);
            var tmp = text.GetComponent<TextMeshProUGUI>();
            tmp.enableAutoSizing = true;
            tmp.fontSizeMax = 50;
            tmp.fontSizeMin = 30;
            FontKit.Apply(tmp, new Color(0.05f, 0.07f, 0.16f), 0.22f);

            var hand = AddRect("Hand", root, stretch: false);
            hand.sizeDelta = new Vector2(200f, 250f);
            hand.pivot = new Vector2(0.3f, 0.95f); // fingertip
            var handImage = hand.gameObject.AddComponent<Image>();
            handImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave2/tap_hand.png");
            handImage.raycastTarget = false;

            var arrow = AddRect("Arrow", root, stretch: false);
            arrow.sizeDelta = new Vector2(150f, 150f);
            var arrowImage = arrow.gameObject.AddComponent<Image>();
            arrowImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave3/ftue_arrow.png");
            arrowImage.raycastTarget = false;
            arrow.gameObject.SetActive(false);

            root.gameObject.SetActive(false);
            var director = new GameObject("FtueDirector").AddComponent<FtueDirector>();
            director.transform.SetParent(canvas, false);
            SetRefs(director, ("canvas", canvas), ("root", group), ("dim", dim), ("hand", hand), ("tip", tip),
                ("tipText", tmp), ("focusRing", ring));
            Sprite Ui(string f) => AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/" + f);
            SetRefs(director, ("arrow", arrow), ("handImage", handImage), ("handUp", Ui("Wave2/tap_hand.png")),
                ("handDown", Ui("Wave3/tap_hand_pressed.png")), ("icon", iconImage));
            SetArray(director, "icons", Ui("Wave3/ftue_icon_reactor.png"), Ui("Wave3/ftue_icon_hold.png"), Ui("Wave3/ftue_icon_weak.png"));
            return director;
        }

        private static FloatingText CreateFloatingNumberPrefab()
        {
            var go = new GameObject("FloatingNumber");
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = FontKit.Font;
            var mat = FontKit.Style(new Color(0.1f, 0.05f, 0.03f), 0.28f);
            if (mat != null) tmp.fontSharedMaterial = mat;
            tmp.fontSize = 5.5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(4f, 1.5f);
            tmp.sortingOrder = OrderVfx + 50;
            tmp.text = "20";
            var ft = go.AddComponent<FloatingText>();
            SetRefs(ft, ("text", tmp));
            go.SetActive(false);
            return SavePrefab<FloatingText>(go, PrefabsDir + "/FloatingNumber.prefab");
        }

        /// <summary>Small bar over a robot, shown once it is damaged. Fill scales from its left edge.</summary>
        private static (GameObject, Transform) CreateHealthBar(Transform parent)
        {
            const float w = 1.05f, h = 0.15f, border = 0.035f;
            var unit = GeneratedSprite("white");
            var px = unit != null ? unit.bounds.size.x : 1f;
            var root = new GameObject("HealthBar");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0.85f, 0f);

            var frameSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave2/hp_bar_frame.png");
            var fillSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/UI/Wave2/hp_bar_fill.png");

            SpriteRenderer Bar(string name, Transform p, Vector2 pos, Vector2 size, Color c, int order, Sprite art = null)
            {
                var s = art != null ? art : unit;
                var sz = s != null ? (Vector2)s.bounds.size : Vector2.one;
                var g = new GameObject(name);
                g.transform.SetParent(p, false);
                g.transform.localPosition = pos;
                g.transform.localScale = new Vector3(size.x / sz.x, size.y / sz.y, 1f);
                var sr = g.AddComponent<SpriteRenderer>();
                sr.sprite = s;
                sr.color = c;
                sr.sortingOrder = order;
                return sr;
            }

            // dark trough, fill, then the (hollow) frame on top
            Bar("Back", root.transform, Vector2.zero, new Vector2(w, h) * 0.92f, new Color(0.07f, 0.1f, 0.18f, 0.9f), OrderMarker - 3);
            if (frameSprite != null) Bar("Frame", root.transform, Vector2.zero, new Vector2(w + border * 2f, h + border * 2f), Color.white, OrderMarker - 1, frameSprite);
            var pivot = new GameObject("Fill").transform;
            pivot.SetParent(root.transform, false);
            pivot.localPosition = new Vector3(-w * 0.5f, 0f, 0f);
            Bar("Bar", pivot, new Vector2(w * 0.5f, 0f), new Vector2(w, h), fillSprite != null ? Color.white : new Color(1f, 0.32f, 0.22f), OrderMarker - 2, fillSprite);
            root.SetActive(false);
            return (root, pivot);
        }

        private static Projectile CreateProjectilePrefab()
        {
            var go = new GameObject("Projectile");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/VFX/Gen/projectile.png"); // points up; Projectile sets transform.up
            sr.sortingOrder = OrderProjectile;
            if (sr.sprite != null) go.transform.localScale = Vector3.one * (30f / PixelsPerUnit / sr.sprite.bounds.size.x);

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
            var head = pivot.Find("Head");
            SetRefs(view, ("aimLine", line), ("crosshair", cross), ("head", head.GetComponent<DirectionalSpriteView>()), ("recoilTarget", head));
            var viewSo = new SerializedObject(view);
            viewSo.FindProperty("muzzleDistance").floatValue = 0.95f; // barrel tip of the 230 px head
            viewSo.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        // ---------- VFX ----------

        private static VfxBurst CreateHitVfx()
        {
            var go = new GameObject("Vfx_Hit");
            var hit = Flipbook(go.transform, "Hit", "hit", 6, 110f, 30f);
            return SaveBurst(go, "Vfx_Hit", new ParticleSystem[0], hit);
        }

        private static VfxBurst CreateExplosionVfx()
        {
            var go = new GameObject("Vfx_Explosion");
            var smoke = Flipbook(go.transform, "Smoke", "Wave2/smoke", 8, 260f, 12f);
            smoke.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            smoke.GetComponent<SpriteRenderer>().sortingOrder = OrderVfx - 1;
            var boom = Flipbook(go.transform, "Explosion", "explosion", 8, 230f, 16f);
            var debrisA = Particles(go.transform, "DebrisA", ParticleMaterial("Vfx_DebrisA", ArtDir + "/VFX/Wave2/debris_01.png"),
                4, 0.5f, 0.8f, 3f, 6f, 0.25f, 0.4f, Color.white, Color.white, 6f);
            var debrisB = Particles(go.transform, "DebrisB", ParticleMaterial("Vfx_DebrisB", ArtDir + "/VFX/Wave2/debris_03.png"),
                4, 0.5f, 0.8f, 3f, 6f, 0.2f, 0.35f, Color.white, Color.white, 6f);
            return SaveBurst(go, "Vfx_Explosion", new[] { debrisA, debrisB }, boom, smoke);
        }

        private static VfxBurst CreateMuzzleVfx()
        {
            var go = new GameObject("Vfx_Muzzle");
            var flash = Flipbook(go.transform, "Flash", "muzzle", 4, 95f, 40f);
            flash.transform.localPosition = new Vector3(0f, 0.25f, 0f); // frames point up; base sits at the muzzle
            return SaveBurst(go, "Vfx_Muzzle", new ParticleSystem[0], flash);
        }

        /// <summary>Flipbook child from Art/VFX/Gen/{prefix}_NN.png scaled to a target width in reference pixels.</summary>
        private static SpriteFlipbook Flipbook(Transform parent, string name, string prefix, int count, float widthPx, float fps)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = OrderVfx;
            sr.enabled = false;
            var frames = new Sprite[count];
            for (var i = 0; i < count; i++)
                frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/VFX/{(prefix.Contains("/") ? prefix : "Gen/" + prefix)}_{i:00}.png");
            sr.sprite = frames[0];
            if (frames[0] != null) go.transform.localScale = Vector3.one * (widthPx / PixelsPerUnit / frames[0].bounds.size.x);
            var fb = go.AddComponent<SpriteFlipbook>();
            var so = new SerializedObject(fb);
            so.FindProperty("target").objectReferenceValue = sr;
            so.FindProperty("framesPerSecond").floatValue = fps;
            var prop = so.FindProperty("frames");
            prop.arraySize = count;
            for (var i = 0; i < count; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return fb;
        }

        private static VfxPulse CreatePulseVfx()
        {
            Directory.CreateDirectory(VfxPrefabsDir);
            var go = new GameObject("Vfx_WeakPulse");
            var ringGo = new GameObject("Ring");
            ringGo.transform.SetParent(go.transform, false);
            var ring = ringGo.AddComponent<SpriteRenderer>();
            var waves = new Sprite[8];
            for (var i = 0; i < waves.Length; i++)
                waves[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/VFX/Gen/shockwave_{i:00}.png");
            ring.sprite = waves[0];
            ring.color = Color.white;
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

            var arcs = new Object[VfxPulse.MaxTargets];
            for (var i = 0; i < arcs.Length; i++)
            {
                var arcGo = new GameObject("Arc" + i);
                arcGo.transform.SetParent(go.transform, false);
                var arc = arcGo.AddComponent<SpriteRenderer>();
                arc.sortingOrder = OrderVfx + 7;
                arc.enabled = false;
                arcs[i] = arc;
            }
            var arcFrames = new Object[8];
            for (var i = 0; i < arcFrames.Length; i++)
                arcFrames[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/VFX/Wave2/chain_arc_{i:00}.png");

            var pulse = go.AddComponent<VfxPulse>();
            var so = new SerializedObject(pulse);
            so.FindProperty("ring").objectReferenceValue = ring;
            var waveProp = so.FindProperty("ringFrames");
            waveProp.arraySize = waves.Length;
            for (var i = 0; i < waves.Length; i++) waveProp.GetArrayElementAtIndex(i).objectReferenceValue = waves[i];
            so.FindProperty("startScale").floatValue = 1.6f; // 350 px frames  PPU ~ 1.37 u
            so.FindProperty("endScale").floatValue = 2.6f;
            so.FindProperty("duration").floatValue = 0.5f;
            var zapProp = so.FindProperty("zaps");
            zapProp.arraySize = zaps.Length;
            for (var i = 0; i < zaps.Length; i++) zapProp.GetArrayElementAtIndex(i).objectReferenceValue = zaps[i];
            so.FindProperty("arcThickness").floatValue = 0.9f;
            so.ApplyModifiedPropertiesWithoutUndo();
            SetArray(pulse, "arcs", arcs);
            SetArray(pulse, "arcFrames", arcFrames);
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

        private static VfxBurst SaveBurst(GameObject go, string name, ParticleSystem[] systems, params SpriteFlipbook[] flipbooks)
        {
            Directory.CreateDirectory(VfxPrefabsDir);
            var burst = go.AddComponent<VfxBurst>();
            var so = new SerializedObject(burst);
            var prop = so.FindProperty("systems");
            prop.arraySize = systems.Length;
            for (var i = 0; i < systems.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = systems[i];
            var fbProp = so.FindProperty("flipbooks");
            fbProp.arraySize = flipbooks.Length;
            for (var i = 0; i < flipbooks.Length; i++) fbProp.GetArrayElementAtIndex(i).objectReferenceValue = flipbooks[i];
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

        /// <summary>World units per reference pixel: the 1080x1920 layout spans 11.25 x 20 units (camera half-height 10).</summary>
        private const float PixelsPerUnit = 96f;
        private const float RoadWidthPx = 150f;

        /// <summary>Reference pixel (origin top-left of the 1080x1920 layout) to world XY (origin at its centre).</summary>
        private static Vector2 RefToWorld(float px, float py) =>
            new Vector2((px - RefWidth * 0.5f) / PixelsPerUnit, (RefHeight * 0.5f - py) / PixelsPerUnit);

        private const string LevelsDir = PrefabsDir + "/Levels";
        private const string CatalogPath = ConfigsDir + "/LevelCatalog.asset";

        /// <summary>
        /// Catalog with at least Level_01. Level prefabs are built only when missing: once created they belong to the
        /// designer (move route points, reactor, turret, decor in the prefab) and regeneration never overwrites them.
        /// </summary>
        private static LevelCatalog GetOrCreateCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<LevelCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            var so = new SerializedObject(catalog);
            var levels = so.FindProperty("levels");
            for (var i = levels.arraySize - 1; i >= 0; i--)
                if (levels.GetArrayElementAtIndex(i).objectReferenceValue == null) levels.DeleteArrayElementAtIndex(i);
            if (levels.arraySize == 0)
            {
                levels.arraySize = 1;
                levels.GetArrayElementAtIndex(0).objectReferenceValue = GetOrCreateFirstLevel();
            }
            // Shipped second level (Red Canyon); added once if the catalog does not list it yet.
            var level2 = GetOrCreateLevel02();
            var listed = false;
            for (var i = 0; i < levels.arraySize; i++) listed |= levels.GetArrayElementAtIndex(i).objectReferenceValue == level2;
            if (!listed)
            {
                levels.arraySize++;
                levels.GetArrayElementAtIndex(levels.arraySize - 1).objectReferenceValue = level2;
            }
            var level3 = GetOrCreateLevel03();
            listed = false;
            for (var i = 0; i < levels.arraySize; i++) listed |= levels.GetArrayElementAtIndex(i).objectReferenceValue == level3;
            if (!listed)
            {
                levels.arraySize++;
                levels.GetArrayElementAtIndex(levels.arraySize - 1).objectReferenceValue = level3;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static LevelDefinition GetOrCreateFirstLevel()
        {
            var path = LevelsDir + "/Level_01.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
            return existing != null ? existing : SavePrefab<LevelDefinition>(BuildLevel01().gameObject, path);
        }

        private static LevelDefinition GetOrCreateLevel02()
        {
            var path = LevelsDir + "/Level_02.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
            if (existing == null) return SavePrefab<LevelDefinition>(BuildLevel02().gameObject, path);
            // migrate prefabs built before the seamless canyon road existed
            var contents = PrefabUtility.LoadPrefabContents(path);
            var line = contents.transform.Find("Road")?.GetComponent<LineRenderer>();
            if (line != null && (line.sharedMaterial == null || line.sharedMaterial.name != "Road_Canyon"))
            {
                ApplyCanyonRoad(line);
                PrefabUtility.SaveAsPrefabAsset(contents, path);
            }
            PrefabUtility.UnloadPrefabContents(contents);
            return AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
        }

        /// <summary>
        /// Level 2 "Red Canyon": built from the Level 1 layout (same turret, road, VFX setup), then re-skinned with the
        /// canyon ground and separate props, a longer double-switchback route and a reactor in the bottom-left.
        /// </summary>
        private static LevelDefinition BuildLevel02()
        {
            var level = BuildLevel01();
            var root = level.transform;
            root.name = "Level_02";

            var ground = root.Find("Environment").GetComponent<SpriteRenderer>();
            ground.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Level/ground_canyon.png");
            if (ground.sprite != null) ground.transform.localScale = Vector3.one * (RefWidth / PixelsPerUnit / ground.sprite.bounds.size.x);

            var road = root.Find("Road").GetComponent<LineRenderer>();
            ApplyCanyonRoad(road);

            // Route: enters from the right under the HUD, two switchbacks, ends on the reactor pad bottom-left.
            var route = root.Find("Route");
            for (var i = route.childCount - 1; i >= 0; i--) Object.DestroyImmediate(route.GetChild(i).gameObject);
            Vector2[] points =
            {
                new Vector2(1230, 420), new Vector2(850, 420), new Vector2(260, 425), new Vector2(150, 500),
                new Vector2(140, 610), new Vector2(240, 690), new Vector2(830, 700), new Vector2(940, 770),
                new Vector2(950, 880), new Vector2(850, 950), new Vector2(260, 960), new Vector2(150, 1030),
                new Vector2(140, 1130), new Vector2(150, 1205),
            };
            for (var i = 0; i < points.Length; i++)
            {
                var p = new GameObject($"P{i:00}").transform;
                p.SetParent(route, false);
                p.localPosition = RefToWorld(points[i].x, points[i].y);
            }

            root.Find("Reactor").localPosition = RefToWorld(150, 1205);

            var props = new GameObject("Props").transform;
            props.SetParent(root, false);
            (string file, float x, float y, float width)[] layout =
            {
                ("prop_oil_rig", 960, 1720, 190), ("prop_fence_h", 560, 1640, 210), ("prop_bush_02", 620, 300, 100),
                ("prop_rock_02", 850, 562, 170), ("prop_cactus_01", 570, 560, 120), ("prop_bush_01", 350, 565, 110),
                ("prop_rock_03", 480, 830, 150), ("prop_barrels", 260, 830, 120), ("prop_cactus_02", 700, 830, 110),
                ("prop_crates", 830, 1150, 190), ("prop_rock_01", 820, 1480, 250), ("prop_antenna", 1000, 1250, 150),
                ("prop_cactus_03", 170, 1560, 160), ("prop_bush_03", 300, 1760, 140), ("prop_rock_05", 700, 1800, 220),
                ("prop_rock_04", 60, 1840, 260), ("prop_bush_02", 1010, 1020, 120),
            };
            foreach (var (file, x, y, width) in layout)
            {
                var pos = RefToWorld(x, y);
                // same depth rule as robots: lower on screen is drawn on top
                WorldSprite(file, props, $"/Props/{file}.png", pos, width, 1000 - Mathf.RoundToInt(pos.y * 20f));
            }

            SetRefs(level, ("config", GetOrCreateLevelConfig2()));
            return level;
        }

        private static LevelDefinition GetOrCreateLevel03()
        {
            var path = LevelsDir + "/Level_03.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
            return existing != null ? existing : SavePrefab<LevelDefinition>(BuildLevel03().gameObject, path);
        }

        /// <summary>
        /// Level 3 "Scorched Pass": the convoy drops in from the TOP edge and zig-zags down three columns
        /// (left, right, centre) to a reactor in the middle, so the turret has to swing across the whole field.
        /// </summary>
        private static LevelDefinition BuildLevel03()
        {
            var level = BuildLevel02();
            var root = level.transform;
            root.name = "Level_03";
            root.Find("Environment").GetComponent<SpriteRenderer>().color = new Color(1f, 0.9f, 0.82f);

            var route = root.Find("Route");
            for (var i = route.childCount - 1; i >= 0; i--) Object.DestroyImmediate(route.GetChild(i).gameObject);
            Vector2[] points =
            {
                new Vector2(900, -160), new Vector2(900, 330), new Vector2(860, 420), new Vector2(760, 460),
                new Vector2(320, 470), new Vector2(200, 520), new Vector2(150, 620), new Vector2(150, 760),
                new Vector2(200, 860), new Vector2(320, 900), new Vector2(760, 900), new Vector2(880, 950),
                new Vector2(920, 1050), new Vector2(880, 1140), new Vector2(760, 1180), new Vector2(600, 1185),
                new Vector2(470, 1190),
            };
            for (var i = 0; i < points.Length; i++)
            {
                var p = new GameObject($"P{i:00}").transform;
                p.SetParent(route, false);
                p.localPosition = RefToWorld(points[i].x, points[i].y);
            }
            // reactor sits at the end of the road, left of the turret
            root.Find("Reactor").localPosition = RefToWorld(300, 1150);
            route.GetChild(route.childCount - 1).localPosition = RefToWorld(300, 1192);

            Object.DestroyImmediate(root.Find("Props").gameObject);
            var props = new GameObject("Props").transform;
            props.SetParent(root, false);
            (string file, float x, float y, float width)[] layout =
            {
                ("prop_rock_02", 520, 300, 180), ("prop_cactus_01", 300, 300, 120), ("prop_antenna", 140, 300, 150),
                ("prop_barrels", 1000, 560, 120), ("prop_rock_03", 520, 690, 160), ("prop_bush_01", 700, 640, 110),
                ("prop_crates", 1000, 790, 170), ("prop_cactus_02", 560, 1050, 110), ("prop_rock_01", 860, 1480, 250),
                ("prop_oil_rig", 960, 1260, 190), ("prop_fence_h", 220, 1520, 210), ("prop_bush_03", 120, 1060, 130),
                ("prop_rock_05", 640, 1800, 220), ("prop_rock_04", 60, 1840, 260), ("prop_cactus_03", 1000, 1800, 150),
            };
            foreach (var (file, x, y, width) in layout)
            {
                var pos = RefToWorld(x, y);
                WorldSprite(file, props, $"/Props/{file}.png", pos, width, 1000 - Mathf.RoundToInt(pos.y * 20f));
            }

            SetRefs(level, ("config", GetOrCreateLevelConfig3()));
            return level;
        }

        private static LevelConfig GetOrCreateLevelConfig3()
        {
            var path = ConfigsDir + "/Level3.asset";
            var config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            if (config != null) return config;
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(GetOrCreateLevelConfig2()), path);
            config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            var so = new SerializedObject(config);
            so.FindProperty("displayName").stringValue = "LEVEL 3";
            so.FindProperty("title").stringValue = "Scorched Pass";
            so.FindProperty("standardHp").intValue = 140;
            so.FindProperty("leaderTravelTime").floatValue = 28f;
            var waves = so.FindProperty("waves");
            if (waves != null) waves.intValue = 4;
            so.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }

        private static void ApplyCanyonRoad(LineRenderer road)
        {
            var file = ArtDir + "/Level/road_tile_canyon.png";
            road.sharedMaterial = ParticleMaterial("Road_Canyon", file);
            road.startColor = road.endColor = Color.white;
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(file);
            var tileLength = tex != null ? road.widthMultiplier * tex.width / (float)tex.height : 5f;
            road.textureScale = new Vector2(1f / tileLength, 1f);
        }

        private static LevelConfig GetOrCreateLevelConfig2()
        {
            var path = ConfigsDir + "/Level2.asset";
            var config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            if (config != null) return config;
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(GetOrCreateLevelConfig()), path);
            config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            var so = new SerializedObject(config);
            so.FindProperty("displayName").stringValue = "LEVEL 2";
            so.FindProperty("title").stringValue = "Red Canyon";
            so.FindProperty("standardHp").intValue = 120;  // tougher robots
            so.FindProperty("leaderTravelTime").floatValue = 30f; // faster and tougher than level 1
            so.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }

        /// <summary>Copies the last level prefab and its config into Level_NN and appends it to the catalog.</summary>
        [MenuItem("RoboConvoy/New Level")]
        public static void NewLevel()
        {
            var catalog = GetOrCreateCatalog();
            var last = catalog.Get(catalog.Count - 1);
            var n = catalog.Count + 1;
            var prefabPath = $"{LevelsDir}/Level_{n:00}.prefab";
            var configPath = $"{ConfigsDir}/Level{n}.asset";
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(last), prefabPath);
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(last.Config), configPath);
            var config = AssetDatabase.LoadAssetAtPath<LevelConfig>(configPath);
            var cso = new SerializedObject(config);
            cso.FindProperty("displayName").stringValue = $"LEVEL {n}";
            cso.ApplyModifiedPropertiesWithoutUndo();

            var prefab = AssetDatabase.LoadAssetAtPath<LevelDefinition>(prefabPath);
            var pso = new SerializedObject(prefab);
            pso.FindProperty("config").objectReferenceValue = config;
            pso.ApplyModifiedPropertiesWithoutUndo();

            var so = new SerializedObject(catalog);
            var levels = so.FindProperty("levels");
            levels.arraySize++;
            levels.GetArrayElementAtIndex(levels.arraySize - 1).objectReferenceValue = prefab;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            AssetDatabase.OpenAsset(prefab.gameObject);
            Debug.Log($"[RoboConvoy] {prefabPath} created: move the Route points, Reactor and Turret, tune {configPath}.");
        }

        /// <summary>
        /// First level, laid out from the approved concept: environment art without a road, route points as children
        /// of "Route" (the road and arrows follow them), reactor on its pad and the turret.
        /// </summary>
        private static LevelDefinition BuildLevel01()
        {
            var root = new GameObject("Level_01");
            WorldSprite("Environment", root.transform, "/Level/bg_environment.png", Vector2.zero, RefWidth, OrderGround);

            var convoyRoot = new GameObject("Convoy");
            convoyRoot.transform.SetParent(root.transform, false);

            var reactor = new GameObject("Reactor").transform;
            reactor.SetParent(root.transform, false);
            reactor.localPosition = RefToWorld(919, 1159);
            WorldSprite("Pad", reactor, "/Reactor/Gen/pad.png", RefToWorld(919, 1175) - RefToWorld(919, 1159), 230, OrderReactor);
            var glow = WorldSprite("Glow", reactor, "/Reactor/Gen/glow.png", RefToWorld(919, 1085) - RefToWorld(919, 1159), 300, OrderReactor + 1);
            glow.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.75f);
            var glowPulse = glow.gameObject.AddComponent<IdlePulse>();
            SetFloat(glowPulse, "scaleAmount", 0.06f);
            SetFloat(glowPulse, "alphaAmount", 0.25f);
            WorldSprite("Housing", reactor, "/Reactor/Gen/housing.png", RefToWorld(919, 1080) - RefToWorld(919, 1159), 220, OrderReactor + 2);
            var core = WorldSprite("Core", reactor, "/Reactor/Gen/core.png", RefToWorld(919, 1090) - RefToWorld(919, 1159), 104, OrderReactor + 3);
            var corePulse = core.gameObject.AddComponent<IdlePulse>();
            SetFloat(corePulse, "speed", 4f);
            SetFloat(corePulse, "scaleAmount", 0.05f);

            var turret = new GameObject("TurretPivot").transform;
            turret.SetParent(root.transform, false);
            turret.localPosition = RefToWorld(473, 1372);
            WorldSprite("Base", turret, "/Turret/base_gen.png", new Vector2(0f, -40f / PixelsPerUnit), 330, OrderTurret);
            var head = WorldSprite("Head", turret, "/Turret/Head/Head_08.png", Vector2.zero, 230, OrderTurret + 1);
            var headView = head.gameObject.AddComponent<DirectionalSpriteView>();
            SetRefs(headView, ("set", GetOrCreateSpriteSet("Head", ArtDir + "/Turret/Head")), ("target", head.GetComponent<SpriteRenderer>()));
            var turretView = CreateTurretView(turret);

            var route = new GameObject("Route").transform;
            route.SetParent(root.transform, false);
            // Road centre line (reference pixels), entering from the left edge and ending on the reactor pad.
            Vector2[] points =
            {
                new Vector2(-150, 509), new Vector2(200, 509), new Vector2(600, 509), new Vector2(870, 515),
                new Vector2(950, 560), new Vector2(985, 640), new Vector2(960, 760), new Vector2(890, 830),
                new Vector2(750, 845), new Vector2(400, 845), new Vector2(180, 850), new Vector2(95, 920),
                new Vector2(80, 1010), new Vector2(110, 1100), new Vector2(200, 1160), new Vector2(500, 1164),
                new Vector2(800, 1164), new Vector2(880, 1162),
            };
            for (var i = 0; i < points.Length; i++)
            {
                var p = new GameObject($"P{i:00}").transform;
                p.SetParent(route, false);
                p.localPosition = RefToWorld(points[i].x, points[i].y);
            }

            var routeVisual = CreateRouteVisual(root.transform);

            var level = root.AddComponent<LevelDefinition>();
            SetRefs(level,
                ("config", GetOrCreateLevelConfig()),
                ("route", route),
                ("turretPivot", turret),
                ("turretView", turretView),
                ("reactor", reactor),
                ("convoyRoot", convoyRoot.transform),
                ("routeVisual", routeVisual));
            return level;
        }

        /// <summary>Tiled road texture along the route (U runs along the road) plus chevron settings.</summary>
        private static RouteVisual CreateRouteVisual(Transform parent)
        {
            var go = new GameObject("Road");
            go.transform.SetParent(parent, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.widthMultiplier = RoadWidthPx / PixelsPerUnit;
            line.numCornerVertices = 4;
            line.textureMode = LineTextureMode.Tile;
            line.alignment = LineAlignment.TransformZ;

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtDir + "/Level/road_tile.png");
            line.sharedMaterial = ParticleMaterial("Road", ArtDir + "/Level/road_tile.png");
            var tileLength = tex != null ? line.widthMultiplier * tex.width / (float)tex.height : 5f;
            line.textureScale = new Vector2(1f / tileLength, 1f);
            line.startColor = line.endColor = Color.white;
            line.sortingOrder = OrderRoad;

            var visual = go.AddComponent<RouteVisual>();
            SetRefs(visual, ("road", line), ("arrowSprite", AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/Level/road_arrow.png")));
            SetFloat(visual, "arrowWidth", 62f / PixelsPerUnit);
            SetFloat(visual, "visibleHalfWidth", RefWidth * 0.5f / PixelsPerUnit - 0.3f);
            var so = new SerializedObject(visual);
            so.FindProperty("arrowSortingOrder").intValue = OrderRoad + 1;
            so.ApplyModifiedPropertiesWithoutUndo();
            return visual;
        }

        private static void SetFloat(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>World sprite from Art scaled to a target width in reference pixels (1 px = 1/96 unit).</summary>
        private static Transform WorldSprite(string name, Transform parent, string artPath, Vector2 pos, float widthPx, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + artPath);
            sr.sortingOrder = order;
            if (sr.sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {ArtDir}{artPath}");
            else go.transform.localScale = Vector3.one * (widthPx / PixelsPerUnit / sr.sprite.bounds.size.x);
            return go.transform;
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
