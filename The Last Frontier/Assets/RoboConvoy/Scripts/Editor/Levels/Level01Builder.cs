using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class Level01Builder
    {
        private static readonly Vector2[] Route =
        {
            new Vector2(-150, 509), new Vector2(200, 509), new Vector2(600, 509), new Vector2(870, 515),
            new Vector2(950, 560), new Vector2(985, 640), new Vector2(960, 760), new Vector2(890, 830),
            new Vector2(750, 845), new Vector2(400, 845), new Vector2(180, 850), new Vector2(95, 920),
            new Vector2(80, 1010), new Vector2(110, 1100), new Vector2(200, 1160), new Vector2(500, 1164),
            new Vector2(800, 1164), new Vector2(880, 1162),
        };

        public static LevelDefinition GetOrCreate()
        {
            var path = LevelsDir + "/Level_01.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<LevelDefinition>(path);
            return existing != null ? existing : SavePrefab<LevelDefinition>(Build().gameObject, path);
        }

        public static LevelDefinition Build()
        {
            var root = new GameObject("Level_01").transform;
            WorldSprite("Environment", root, "/Level/bg_environment.png", Vector2.zero, RefWidth, OrderGround);
            var convoyRoot = NewChild("Convoy", root).transform;
            var reactor = ReactorBuilder.Create(root);
            var (turret, turretView) = TurretBuilder.Create(root);
            var route = RouteBuilder.Create(root, Route);
            var level = root.gameObject.AddComponent<LevelDefinition>();
            SetRefs(level, ("config", LevelConfigBuilder.Level1()), ("route", route), ("turretPivot", turret), ("turretView", turretView),
                ("reactor", reactor), ("convoyRoot", convoyRoot), ("routeVisual", RoadBuilder.Create(root)));
            return level;
        }
    }
}
