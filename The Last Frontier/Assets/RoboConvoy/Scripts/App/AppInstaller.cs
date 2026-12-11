using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Composition root for app-lifetime services. Lives on Resources/ProjectContext.prefab.</summary>
    public sealed class AppInstaller : MonoInstaller
    {
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private AppBootstrap bootstrap;
        [SerializeField] private AudioLibrary audioLibrary;

        public override void InstallBindings()
        {
            if (audioMixer != null) Container.BindInstance(audioMixer);
            if (audioLibrary != null) Container.BindInstance(audioLibrary);

            Container.Bind<SettingsStorage>().AsSingle();
            Container.Bind<SettingsService>().AsSingle();
            Container.BindInterfacesAndSelfTo<AudioService>().AsSingle();
            Container.Bind<HapticsService>().AsSingle();
            Container.Bind<SceneFlow>().AsSingle();
            Container.Bind<LevelSelection>().AsSingle();
            Container.BindInterfacesAndSelfTo<AppBootstrap>().FromInstance(bootstrap).AsSingle();
        }
    }
}
