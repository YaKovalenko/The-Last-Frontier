using UnityEngine;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SceneScaffold;
using static RoboConvoy.Editor.SerializedRefs;

namespace RoboConvoy.Editor
{
    internal static class GameplaySceneBuilder
    {
        private static readonly Color Ground = new Color(0.96f, 0.56f, 0.26f);

        public static string Build()
        {
            GeneratedTextures.Generate();
            DerivedArt.Generate();
            var scene = NewEmptyScene();
            var camera = CreateGameplayCamera();
            CreateEventSystem();
            var ui = GameplayUiBuilder.Build(CreateCanvas());
            var installer = AddSceneContext<GameplayInstaller>();
            BindInstaller(installer, camera, ui);
            FeelBuilder.Build(camera, ui);
            return Save(scene, SceneNames.Gameplay);
        }

        private static Camera CreateGameplayCamera()
        {
            var camera = CreateCamera();
            camera.backgroundColor = Ground;
            var halfExtents = new Vector2(RefWidth * 0.5f / PixelsPerUnit, RefHeight * 0.5f / PixelsPerUnit);
            SetVector2(camera.gameObject.AddComponent<CameraFitter>(), "halfExtents", halfExtents);
            return camera;
        }

        private static void BindInstaller(GameplayInstaller installer, Camera camera, GameplayUi ui)
        {
            SetRefs(installer, ("levelCatalog", LevelCatalogBuilder.GetOrCreate()), ("levelRoot", new GameObject("LevelRoot").transform),
                ("gameplayCamera", camera), ("modulePrefab", ModulePrefabBuilder.Build()),
                ("projectilePrefab", ProjectilePrefabBuilder.Build()), ("projectileRoot", new GameObject("Projectiles").transform));
            SetRefs(installer, ("hudView", ui.Hud), ("pauseView", ui.Pause), ("resultView", ui.Result), ("settingsPanelView", ui.Settings));
            SetArray(installer, "upgradeCards", ui.Cards);
            SetRefs(installer, ("hitVfx", VfxPrefabBuilder.Hit()), ("explosionVfx", VfxPrefabBuilder.Explosion()),
                ("muzzleVfx", VfxPrefabBuilder.Muzzle()), ("pulseVfx", PulseVfxBuilder.Build()), ("vfxRoot", new GameObject("Vfx").transform));
        }
    }
}
