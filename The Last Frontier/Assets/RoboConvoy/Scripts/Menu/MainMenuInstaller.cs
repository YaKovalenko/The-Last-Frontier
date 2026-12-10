using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public sealed class MainMenuInstaller : MonoInstaller
    {
        [SerializeField] private MainMenuView mainMenuView;
        [SerializeField] private SettingsPanelView settingsPanelView;

        public override void InstallBindings()
        {
            Container.BindInstance(mainMenuView);
            Container.BindInstance(settingsPanelView);
            Container.BindInterfacesAndSelfTo<SettingsPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<MainMenuPresenter>().AsSingle();
        }
    }
}
