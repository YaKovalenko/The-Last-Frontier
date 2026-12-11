namespace RoboConvoy.Editor
{
    internal static class EditorPaths
    {
        public const string Root = "Assets/RoboConvoy";
        public const string ScenesDir = Root + "/Scenes";
        public const string ResourcesDir = Root + "/Resources";
        public const string ProjectContextPath = ResourcesDir + "/ProjectContext.prefab";
        public const string ConfigsDir = Root + "/Configs";
        public const string PrefabsDir = Root + "/Prefabs";
        public const string VfxPrefabsDir = PrefabsDir + "/Vfx";
        public const string LevelsDir = PrefabsDir + "/Levels";
        public const string UiPrefabsDir = PrefabsDir + "/UI";
        public const string AtlasDir = Root + "/Atlases";
        public const string CatalogPath = ConfigsDir + "/LevelCatalog.asset";
        public const string ArtDir = Root + "/Art";
        public const string GeneratedArtDir = ArtDir + "/Generated";
        public const string MaterialsDir = Root + "/Materials";
        public const string AudioDir = Root + "/Audio";
        public const string KitArt = "/UI/Wave4/";
        public const string HudArt = "/UI/Wave5/";
        public const string VersionStampPath = "ProjectSettings/RoboConvoyGenerator.txt";

        public static string ScenePath(string name) => $"{ScenesDir}/{name}.unity";
    }
}
