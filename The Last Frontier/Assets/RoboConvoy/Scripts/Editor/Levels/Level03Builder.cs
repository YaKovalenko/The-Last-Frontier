using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class Level03Builder
    {
        private static readonly Vector2[] Route =
        {
            new Vector2(900, -160), new Vector2(900, 330), new Vector2(860, 420), new Vector2(760, 460),
            new Vector2(320, 470), new Vector2(200, 520), new Vector2(150, 620), new Vector2(150, 760),
            new Vector2(200, 860), new Vector2(320, 900), new Vector2(760, 900), new Vector2(880, 950),
            new Vector2(920, 1050), new Vector2(880, 1140), new Vector2(760, 1180), new Vector2(600, 1185),
            new Vector2(470, 1190),
        };

        private static readonly (string, float, float, float)[] Props =
        {
            ("prop_rock_02", 520, 300, 180), ("prop_cactus_01", 300, 300, 120), ("prop_antenna", 140, 300, 150),
            ("prop_barrels", 1000, 560, 120), ("prop_rock_03", 520, 690, 160), ("prop_bush_01", 700, 640, 110),
            ("prop_crates", 1000, 790, 170), ("prop_cactus_02", 560, 1050, 110), ("prop_rock_01", 860, 1480, 250),
            ("prop_oil_rig", 960, 1260, 190), ("prop_fence_h", 220, 1520, 210), ("prop_bush_03", 120, 1060, 130),
            ("prop_rock_05", 640, 1800, 220), ("prop_rock_04", 60, 1840, 260), ("prop_cactus_03", 1000, 1800, 150),
        };

        public static LevelDefinition GetOrCreate()
        {
            var path = LevelsDir + "/Level_03.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
            return existing != null ? existing : SavePrefab<LevelDefinition>(Build().gameObject, path);
        }

        private static LevelDefinition Build()
        {
            var level = Level02Builder.Build();
            var root = level.transform;
            root.name = "Level_03";
            root.Find("Environment").GetComponent<SpriteRenderer>().color = new Color(1f, 0.9f, 0.82f);
            MoveRouteAndReactor(root);
            PropsBuilder.Replace(root, Props);
            SetRefs(level, ("config", LevelConfigBuilder.Level3()));
            return level;
        }

        private static void MoveRouteAndReactor(Transform root)
        {
            var route = root.Find("Route");
            RouteBuilder.Replace(route, Route);
            root.Find("Reactor").localPosition = RefToWorld(300, 1150);
            route.GetChild(route.childCount - 1).localPosition = RefToWorld(300, 1192);
        }
    }
}
