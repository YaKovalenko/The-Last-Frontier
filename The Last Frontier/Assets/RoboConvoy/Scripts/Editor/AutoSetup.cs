using System.IO;
using TMPro;
using UnityEditor;

namespace RoboConvoy.Editor
{
    /// <summary>
    /// First-open convenience: if the generated scenes are missing, imports TMP Essentials (when needed)
    /// and runs the scene generator once. Never overwrites existing scenes.
    /// </summary>
    [InitializeOnLoad]
    internal static class AutoSetup
    {
        static AutoSetup()
        {
            if (ProjectSetupTool.ScenesExist()) return;
            EditorApplication.delayCall += Run;
        }

        private static void Run()
        {
            if (ProjectSetupTool.ScenesExist() || EditorApplication.isPlayingOrWillChangePlaymode) return;

            if (TMP_Settings.defaultFontAsset == null && !Directory.Exists("Assets/TextMesh Pro"))
            {
                AssetDatabase.importPackageCompleted += OnImported;
                TMP_PackageResourceImporter.ImportResources(true, false, false);
                return;
            }

            ProjectSetupTool.Generate();
        }

        private static void OnImported(string _)
        {
            AssetDatabase.importPackageCompleted -= OnImported;
            EditorApplication.delayCall += Run;
        }
    }
}
