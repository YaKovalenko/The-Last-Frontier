using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    public static class ProjectSetupTool
    {
        public const int GeneratorVersion = 41;

        [MenuItem("RoboConvoy/Setup/Reimport Art As Sprites")]
        public static void ReimportArt() =>
            AssetDatabase.ImportAsset(ArtImportPostprocessor.ArtRoot, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);

        [MenuItem("RoboConvoy/Setup/Generate Project Context And Scenes")]
        public static void Generate()
        {
            if (!CanGenerate()) return;
            PrepareProject();
            var bootstrap = BuildScenes();
            SpriteAtlasBuilder.Build();
            File.WriteAllText(VersionStampPath, GeneratorVersion.ToString());
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(bootstrap);
            Debug.Log("[RoboConvoy] ProjectContext, Bootstrap, MainMenu and Gameplay generated.");
        }

        private static void PrepareProject()
        {
            ReimportArt();
            BrandingSetup.Apply();
            MobilePlayerSettings.Apply();
            Directory.CreateDirectory(ScenesDir);
            Directory.CreateDirectory(ResourcesDir);
            ProjectContextBuilder.Build();
        }

        [MenuItem("RoboConvoy/Reset FTUE (show tutorial again)")]
        public static void ResetFtue()
        {
            PlayerPrefs.DeleteKey(FtueDirector.DoneKey);
            Debug.Log("[RoboConvoy] FTUE will show on the next Play.");
        }

        public static bool IsUpToDate() =>
            ScenesExist() && File.Exists(VersionStampPath) && File.ReadAllText(VersionStampPath).Trim() == GeneratorVersion.ToString();

        public static bool ScenesExist() =>
            File.Exists(ScenePath(SceneNames.Bootstrap)) && File.Exists(ScenePath(SceneNames.MainMenu)) && File.Exists(ScenePath(SceneNames.Gameplay));

        private static bool CanGenerate()
        {
            if (TMP_Settings.defaultFontAsset != null) return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            EditorUtility.DisplayDialog("TextMeshPro",
                "Import TMP Essential Resources first (Window > TextMeshPro > Import TMP Essential Resources), then run this again.", "OK");
            return false;
        }

        private static string BuildScenes()
        {
            var bootstrap = BootstrapSceneBuilder.Build();
            var menu = MainMenuSceneBuilder.Build();
            var gameplay = GameplaySceneBuilder.Build();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(bootstrap, true),
                new EditorBuildSettingsScene(menu, true),
                new EditorBuildSettingsScene(gameplay, true),
            };
            return bootstrap;
        }
    }
}
