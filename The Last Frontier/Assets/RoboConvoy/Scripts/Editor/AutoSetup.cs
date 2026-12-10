using System.IO;
using TMPro;
using UnityEditor;

namespace RoboConvoy.Editor
{
    /// <summary>
    /// Keeps the generated scenes in sync with the generator: if a scene is missing or was produced by an older
    /// generator version, imports TMP Essentials (when needed) and regenerates. Runs after every script reload
    /// and right before entering Play mode, so pressing Play never starts with stale or missing scenes.
    /// </summary>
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
            EditorApplication.isPlaying = false; // regenerate first, then start Play again
            _playAfterGenerate = true;
            EditorApplication.delayCall += Run;
        }

        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (ProjectSetupTool.IsUpToDate()) { ResumePlay(); return; }

            if (TMP_Settings.defaultFontAsset == null && !Directory.Exists("Assets/TextMesh Pro"))
            {
                AssetDatabase.importPackageCompleted += OnImported;
                TMP_PackageResourceImporter.ImportResources(true, false, false);
                return;
            }

            ProjectSetupTool.Generate();
            ResumePlay();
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
