using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoboConvoy.Editor
{
    internal static class MobileTextureFormats
    {
        public const int MaxSize = 2048;
        private static readonly string[] Platforms = { "Android", "iPhone" };
        private static readonly string[] FullScreenPrefixes = { "bg_", "ground_", "splash", "danger_vignette" };

        public static void Apply(TextureImporter importer, string assetPath)
        {
            var fullScreen = IsFullScreen(assetPath);
            var format = fullScreen || assetPath.Contains("/VFX/") ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4;
            foreach (var platform in Platforms) importer.SetPlatformTextureSettings(Settings(platform, format));
            if (fullScreen) UseFullRectMesh(importer);
        }

        public static TextureImporterPlatformSettings Settings(string platform, TextureImporterFormat format) =>
            new TextureImporterPlatformSettings
            {
                name = platform, overridden = true, format = format, maxTextureSize = MaxSize,
                compressionQuality = (int)TextureCompressionQuality.Normal,
            };

        private static bool IsFullScreen(string assetPath)
        {
            var name = Path.GetFileName(assetPath);
            foreach (var prefix in FullScreenPrefixes)
                if (name.StartsWith(prefix)) return true;
            return false;
        }

        private static void UseFullRectMesh(TextureImporter importer)
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}
