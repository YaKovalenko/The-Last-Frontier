using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;

namespace RoboConvoy.Editor
{
    internal static class NewLevelTool
    {
        [MenuItem("RoboConvoy/New Level")]
        public static void Create()
        {
            var catalog = LevelCatalogBuilder.GetOrCreate();
            var last = catalog.Get(catalog.Count - 1);
            var n = catalog.Count + 1;
            var prefabPath = $"{LevelsDir}/Level_{n:00}.prefab";
            var configPath = $"{ConfigsDir}/Level{n}.asset";
            var config = CopyConfig(last.Config, configPath, n);
            Register(catalog, CopyLevel(last, prefabPath, config));
            Debug.Log($"[RoboConvoy] {prefabPath} created: move the Route points, Reactor and Turret, tune {configPath}.");
        }

        private static void Register(LevelCatalog catalog, LevelDefinition prefab)
        {
            Edit(catalog, so => LevelCatalogBuilder.Append(so.FindProperty("levels"), prefab));
            AssetDatabase.SaveAssets();
            AssetDatabase.OpenAsset(prefab.gameObject);
        }

        private static LevelConfig CopyConfig(LevelConfig source, string path, int number)
        {
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source), path);
            var config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            SetString(config, "displayName", $"LEVEL {number}");
            return config;
        }

        private static LevelDefinition CopyLevel(LevelDefinition source, string path, LevelConfig config)
        {
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source), path);
            var prefab = AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
            SetRefs(prefab, ("config", config));
            return prefab;
        }
    }
}
