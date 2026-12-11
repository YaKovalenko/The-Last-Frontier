using Zenject;

namespace RoboConvoy
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings() => Container.BindInterfacesTo<BootstrapEntry>().AsSingle();
    }

    public class BootstrapEntry : IInitializable
    {
        private readonly SceneFlow _sceneFlow;

        public BootstrapEntry(SceneFlow sceneFlow) => _sceneFlow = sceneFlow;

        public void Initialize() => _sceneFlow.LoadMainMenu();
    }
}
