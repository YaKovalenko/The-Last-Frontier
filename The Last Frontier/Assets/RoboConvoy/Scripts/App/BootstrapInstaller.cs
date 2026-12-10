using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Entry scene (build index 0). ProjectContext is created by Zenject from Resources when this scene's
    /// SceneContext starts; the scene itself only forwards to the main menu. MainMenu and Gameplay can
    /// still be started directly from the Editor.
    /// </summary>
    public sealed class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings() => Container.BindInterfacesTo<BootstrapEntry>().AsSingle();
    }

    public sealed class BootstrapEntry : IInitializable
    {
        private readonly SceneFlow _sceneFlow;

        public BootstrapEntry(SceneFlow sceneFlow) => _sceneFlow = sceneFlow;

        public void Initialize() => _sceneFlow.LoadMainMenu();
    }
}
