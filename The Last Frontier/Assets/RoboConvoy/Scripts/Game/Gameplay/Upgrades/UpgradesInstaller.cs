using Zenject;

namespace RoboConvoy
{
    public class UpgradesInstaller : Installer<UpgradesInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<UpgradeLevels>().AsSingle();
            Container.Bind<UpgradePrices>().AsSingle();
            Container.BindInterfacesAndSelfTo<UpgradeService>().AsSingle();
            Container.BindInterfacesAndSelfTo<CoinRewards>().AsSingle().NonLazy();
            Container.Bind<AbilityTargets>().AsSingle();
            Container.BindInterfacesAndSelfTo<RocketAbility>().AsSingle();
            Container.BindInterfacesAndSelfTo<TeslaAbility>().AsSingle();
            Container.BindInterfacesAndSelfTo<ReactorRepair>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<UpgradeBarPresenter>().AsSingle();
        }
    }
}
