using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class LevelConfigBuilder
    {
        public static LevelConfig Level1()
        {
            var config = LoadOrCreateAsset<LevelConfig>(ConfigsDir + "/Level1.asset");
            SerializedRefs.Edit(config, so =>
            {
                so.FindProperty("standardSprites").objectReferenceValue = SpriteSetBuilder.GetOrCreate("Standard");
                so.FindProperty("weakPointSprites").objectReferenceValue = SpriteSetBuilder.GetOrCreate("WeakPoint");
                so.FindProperty("moduleSpacing").floatValue = 1.45f;
                var travel = so.FindProperty("leaderTravelTime");
                if (Mathf.Approximately(travel.floatValue, 50f)) travel.floatValue = 34f;
            });
            return config;
        }

        public static LevelConfig Level2() => CopyOnce(Level1(), 2, so =>
        {
            Describe(so, "LEVEL 2", "Red Canyon", 120, 30f);
        });

        public static LevelConfig Level3() => CopyOnce(Level2(), 3, so =>
        {
            Describe(so, "LEVEL 3", "Scorched Pass", 140, 28f);
            var waves = so.FindProperty("waves");
            if (waves != null) waves.intValue = 4;
        });

        private static void Describe(SerializedObject so, string displayName, string title, int standardHp, float travelTime)
        {
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("title").stringValue = title;
            so.FindProperty("standardHp").intValue = standardHp;
            so.FindProperty("leaderTravelTime").floatValue = travelTime;
        }

        private static LevelConfig CopyOnce(LevelConfig source, int number, System.Action<SerializedObject> tune)
        {
            var path = $"{ConfigsDir}/Level{number}.asset";
            var config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            if (config != null) return config;
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source), path);
            config = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            SerializedRefs.Edit(config, tune);
            return config;
        }
    }
}
