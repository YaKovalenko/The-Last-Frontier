using System.IO;
using TMPro;
using UnityEditor;

namespace RoboConvoy.Editor
{
    [InitializeOnLoad]
    internal static class AutoSetup
    {
        private static bool _playAfterGenerate;

        static AutoSetup()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            if (ProjectSetupTool.IsUpToDate()) return;
            EditorApplication.delayCall += Run;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode || ProjectSetupTool.IsUpToDate()) return;
            EditorApplication.isPlaying = false;
            _playAfterGenerate = true;
            EditorApplication.delayCall += Run;
        }

        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!ProjectSetupTool.IsUpToDate() && !ImportTmpIfMissing()) ProjectSetupTool.Generate();
            ResumePlay();
        }

        private static bool ImportTmpIfMissing()
        {
            if (TMP_Settings.defaultFontAsset != null || Directory.Exists("Assets/TextMesh Pro")) return false;
            AssetDatabase.importPackageCompleted += OnImported;
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            return true;
        }

        private static void ResumePlay()
        {
            if (!_playAfterGenerate || !ProjectSetupTool.IsUpToDate()) return;
            _playAfterGenerate = false;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        private static void OnImported(string _)
        {
            AssetDatabase.importPackageCompleted -= OnImported;
            EditorApplication.delayCall += Run;
        }
    }
}
