using static RoboConvoy.Editor.SceneScaffold;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class BootstrapSceneBuilder
    {
        public static string Build()
        {
            var scene = NewEmptyScene();
            CreateCamera().backgroundColor = Navy;
            AddSceneContext<BootstrapInstaller>();
            return Save(scene, SceneNames.Bootstrap);
        }
    }
}
