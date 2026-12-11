using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class SpriteAtlasBuilder
    {
        private const int MaxPackedSide = 1024;

        public static void Build()
        {
            EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2;
            Directory.CreateDirectory(AtlasDir);
            foreach (var group in GroupUsedSprites()) Save(group.Key, group.Value);
        }

        private static Dictionary<string, List<Object>> GroupUsedSprites()
        {
            var groups = new Dictionary<string, List<Object>>();
            var excluded = new HashSet<string>(AssetDatabase.GetDependencies(MaterialPaths(), false));
            foreach (var path in AssetDatabase.GetDependencies(UsageRoots(), true))
            {
                if (excluded.Contains(path) || !IsPackable(path)) continue;
                var key = GroupOf(path);
                if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<Object>();
                list.Add(AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            }
            return groups;
        }

        private static string[] UsageRoots()
        {
            var roots = new List<string>();
            foreach (var dir in new[] { ScenesDir, PrefabsDir, ConfigsDir })
                foreach (var guid in AssetDatabase.FindAssets("t:Object", new[] { dir })) roots.Add(AssetDatabase.GUIDToAssetPath(guid));
            return roots.ToArray();
        }

        private static string[] MaterialPaths()
        {
            var guids = AssetDatabase.FindAssets("t:Material", new[] { MaterialsDir });
            var paths = new string[guids.Length];
            for (var i = 0; i < guids.Length; i++) paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            return paths;
        }

        private static bool IsPackable(string path)
        {
            if (!path.StartsWith(ArtDir) || !path.EndsWith(".png") || path.Contains("/Branding/")) return false;
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer) || importer.textureType != TextureImporterType.Sprite) return false;
            importer.GetSourceTextureWidthAndHeight(out var w, out var h);
            return importer.wrapMode == TextureWrapMode.Clamp && w <= MaxPackedSide && h <= MaxPackedSide;
        }

        private static string GroupOf(string path)
        {
            if (path.Contains("/UI/")) return "UI";
            if (path.Contains("/VFX/")) return "Vfx";
            if (path.Contains("/Convoy/")) return "Convoy";
            return "World";
        }

        private static void Save(string name, List<Object> sprites)
        {
            var path = $"{AtlasDir}/{name}.spriteatlasv2";
            var atlas = new SpriteAtlasAsset();
            atlas.Add(sprites.ToArray());
            SpriteAtlasAsset.Save(atlas, path);
            AssetDatabase.ImportAsset(path);
            Configure((SpriteAtlasImporter)AssetImporter.GetAtPath(path), name == "Vfx");
        }

        private static void Configure(SpriteAtlasImporter importer, bool lossy)
        {
            importer.includeInBuild = true;
            importer.packingSettings = new SpriteAtlasPackingSettings { enableRotation = false, enableTightPacking = false, padding = 4 };
            importer.textureSettings = new SpriteAtlasTextureSettings { readable = false, generateMipMaps = false, sRGB = true, filterMode = FilterMode.Bilinear };
            var format = lossy ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4;
            importer.SetPlatformSettings(MobileTextureFormats.Settings("Android", format));
            importer.SetPlatformSettings(MobileTextureFormats.Settings("iPhone", format));
            importer.SaveAndReimport();
        }
    }
}
