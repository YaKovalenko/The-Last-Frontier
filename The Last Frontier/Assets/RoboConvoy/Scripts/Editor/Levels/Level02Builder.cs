using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class Level02Builder
    {
        private const string Path = LevelsDir + "/Level_02.prefab";

        private static readonly Vector2[] Route =
        {
            new Vector2(1230, 420), new Vector2(850, 420), new Vector2(260, 425), new Vector2(150, 500),
            new Vector2(140, 610), new Vector2(240, 690), new Vector2(830, 700), new Vector2(940, 770),
            new Vector2(950, 880), new Vector2(850, 950), new Vector2(260, 960), new Vector2(150, 1030),
            new Vector2(140, 1130), new Vector2(150, 1205),
        };

        private static readonly (string, float, float, float)[] Props =
        {
            ("prop_oil_rig", 960, 1720, 190), ("prop_fence_h", 560, 1640, 210), ("prop_bush_02", 620, 300, 100),
            ("prop_rock_02", 850, 562, 170), ("prop_cactus_01", 570, 560, 120), ("prop_bush_01", 350, 565, 110),
            ("prop_rock_03", 480, 830, 150), ("prop_barrels", 260, 830, 120), ("prop_cactus_02", 700, 830, 110),
            ("prop_crates", 830, 1150, 190), ("prop_rock_01", 820, 1480, 250), ("prop_antenna", 1000, 1250, 150),
            ("prop_cactus_03", 170, 1560, 160), ("prop_bush_03", 300, 1760, 140), ("prop_rock_05", 700, 1800, 220),
            ("prop_rock_04", 60, 1840, 260), ("prop_bush_02", 1010, 1020, 120),
        };

        public static LevelDefinition GetOrCreate()
        {
            var existing = AssetDatabase.LoadAssetAtPath<LevelDefinition>(Path);
            if (existing == null) return SavePrefab<LevelDefinition>(Build().gameObject, Path);
            UpgradeRoad();
            return AssetDatabase.LoadAssetAtPath<LevelDefinition>(Path);
        }

        public static LevelDefinition Build()
        {
            var level = Level01Builder.Build();
            var root = level.transform;
            root.name = "Level_02";
            ApplyCanyonGround(root.Find("Environment").GetComponent<SpriteRenderer>());
            RoadBuilder.ApplyCanyon(root.Find("Road").GetComponent<LineRenderer>());
            RouteBuilder.Replace(root.Find("Route"), Route);
            root.Find("Reactor").localPosition = RefToWorld(150, 1205);
            PropsBuilder.Replace(root, Props);
            SetRefs(level, ("config", LevelConfigBuilder.Level2()));
            return level;
        }

        private static void ApplyCanyonGround(SpriteRenderer ground)
        {
            ground.sprite = LoadSprite("/Level/ground_canyon.png");
            FitWidth(ground.transform, ground.sprite, RefWidth);
        }

        private static void UpgradeRoad()
        {
            var contents = PrefabUtility.LoadPrefabContents(Path);
            var line = contents.transform.Find("Road")?.GetComponent<LineRenderer>();
            if (line != null && (line.sharedMaterial == null || line.sharedMaterial.name != RoadBuilder.CanyonMaterial))
            {
                RoadBuilder.ApplyCanyon(line);
                PrefabUtility.SaveAsPrefabAsset(contents, Path);
            }
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }
}
