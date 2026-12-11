using Zenject;

namespace RoboConvoy
{
    public class FeelInstaller : Installer<FeelInstaller>
    {
        public override void InstallBindings()
        {
            BindInfrastructure();
            BindEffects();
            BindFeedback();
        }

        private void BindInfrastructure()
        {
            Container.Bind<FeelSettings>().FromComponentInHierarchy().AsSingle();
            Container.Bind<FxSprites>().AsSingle();
            Container.Bind<ConvoyPositions>().AsSingle();
            Container.Bind<TurretMuzzle>().AsSingle();
            Container.Bind<FloatingNumbers>().AsSingle();
            Container.Bind<WreckSpawner>().AsSingle();
        }

        private void BindEffects()
        {
            Container.BindInterfacesAndSelfTo<FlipbookPlayer>().AsSingle();
            Container.BindInterfacesAndSelfTo<DecalLayer>().AsSingle();
            Container.BindInterfacesAndSelfTo<BannerPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<HitStop>().AsSingle();
            Container.BindInterfacesAndSelfTo<ReactorHitAnimation>().AsSingle();
        }

        private void BindFeedback()
        {
            Container.BindInterfacesTo<DamageNumbers>().AsSingle();
            Container.BindInterfacesTo<KillFeedback>().AsSingle();
            Container.BindInterfacesTo<WaveBanners>().AsSingle();
            Container.Bind<ReactorDestruction>().AsSingle();
            Container.BindInterfacesTo<ReactorFeedback>().AsSingle();
            Container.BindInterfacesTo<CoinFeedback>().AsSingle();
            Container.BindInterfacesTo<RocketFx>().AsSingle();
            Container.BindInterfacesTo<TeslaFx>().AsSingle();
            Container.BindInterfacesTo<TurretChargeFx>().AsSingle();
            Container.BindInterfacesTo<DangerWarning>().AsSingle();
        }
    }
}
