using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RoboConvoy.Editor
{
    public static class QaCapture
    {
        private const string GameplayScene = "Assets/RoboConvoy/Scenes/Gameplay.unity";

        [MenuItem("RoboConvoy/QA/Capture Screens And Levels")]
        public static void Run()
        {
            ProjectSetupTool.Generate();
            Directory.CreateDirectory(QaScreens.Out);
            CaptureMenu();
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(EditorPaths.CatalogPath);
            for (var i = 0; i < catalog.Count; i++) CaptureLevel(catalog.Get(i), i);
            QaBalanceReport.Log(catalog);
            Debug.Log("[QA] done: " + Path.GetFullPath(QaScreens.Out));
            EditorSceneManager.OpenScene(EditorPaths.ScenePath(SceneNames.Bootstrap));
        }

        private static void CaptureMenu()
        {
            EditorSceneManager.OpenScene(EditorPaths.ScenePath(SceneNames.MainMenu));
            QaScreens.Shot("menu");
            QaScreens.Toggle("SettingsPanel", true);
            QaScreens.Toggle("MainMenu", false);
            QaScreens.Shot("settings");
        }

        private static void CaptureLevel(LevelDefinition prefab, int index)
        {
            EditorSceneManager.OpenScene(GameplayScene);
            QaConvoyPreview.Place(Object.Instantiate(prefab));
            QaScreens.Shot($"level{index + 1}");
            if (index == 0) CapturePanels();
        }

        private static void CapturePanels()
        {
            QaScreens.ShowOnly("ftue", "Ftue");
            QaScreens.ShowOnly("banner", "Banner", "Ftue");
            QaScreens.ShowOnly("pause", "PausePanel", "Banner");
            QaScreens.Toggle("Defeat", false);
            QaScreens.ShowOnly("victory", "ResultPanel", "PausePanel");
            QaScreens.ShowOnly("defeat", "Defeat", "Victory");
        }
    }
}
