using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RoboConvoy.Editor
{
    internal static class BrandingSetup
    {
        private const string IconPath = EditorPaths.ArtDir + "/Branding/app_icon.png";
        private const string ClearLayerPath = EditorPaths.GeneratedArtDir + "/icon_clear.png";
        private const int LayerSize = 432;

        public static void Apply()
        {
            DisableSplash();
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null) return;
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            ApplyAndroidIcons(icon, ClearLayer());
        }

        private static void DisableSplash()
        {
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[0];
        }

        private static void ApplyAndroidIcons(Texture2D icon, Texture2D clear)
        {
            foreach (var kind in PlayerSettings.GetSupportedIconKindsForPlatform(BuildTargetGroup.Android))
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
                var adaptive = kind.ToString().Contains("Adaptive");
                foreach (var platformIcon in icons) platformIcon.SetTextures(adaptive ? new[] { icon, clear } : new[] { icon });
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
            }
        }

        private static Texture2D ClearLayer()
        {
            if (!File.Exists(ClearLayerPath)) WriteClearLayer();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(ClearLayerPath);
        }

        private static void WriteClearLayer()
        {
            Directory.CreateDirectory(EditorPaths.GeneratedArtDir);
            var tex = new Texture2D(LayerSize, LayerSize, TextureFormat.RGBA32, false);
            tex.SetPixels32(new Color32[LayerSize * LayerSize]);
            File.WriteAllBytes(ClearLayerPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(ClearLayerPath);
        }
    }
}
