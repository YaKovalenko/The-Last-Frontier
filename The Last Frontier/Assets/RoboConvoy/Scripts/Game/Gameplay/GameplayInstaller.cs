using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class GameplayInstaller : MonoInstaller
    {
        private const int ProjectilePoolMargin = 4;

        [SerializeField] private LevelCatalog levelCatalog;
        [SerializeField] private Transform levelRoot;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private ConvoyModuleView modulePrefab;
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform projectileRoot;
        [SerializeField] private HudView hudView;
        [SerializeField] private PauseView pauseView;
        [SerializeField] private ResultView resultView;
        [SerializeField] private SettingsPanelView settingsPanelView;
        [SerializeField] private UpgradeCardView[] upgradeCards = new UpgradeCardView[0];

        [Header("VFX")]
        [SerializeField] private VfxBurst hitVfx;
        [SerializeField] private VfxBurst explosionVfx;
        [SerializeField] private VfxBurst muzzleVfx;
        [SerializeField] private VfxPulse pulseVfx;
        [SerializeField] private Transform vfxRoot;

        public override void InstallBindings()
        {
            var level = BindLevel();
            BindViews(level);
            BindRules(level.Config);
            BindConvoy(level);
            BindTurret(level.Config);
            BindUpgrades();
            BindVfx();
            BindFlow();
            BindPresentation();
        }

        private LevelDefinition BindLevel()
        {
            var selection = Container.Resolve<LevelSelection>();
            Container.BindInstance(levelCatalog);
            var level = Instantiate(levelCatalog.Get(selection.Index), levelRoot);
            level.name = "Level";
            Container.BindInstance(level.Config);
            Container.BindInstance(level);
            return level;
        }

        private void BindViews(LevelDefinition level)
        {
            Container.BindInstance(gameplayCamera);
            Container.BindInterfacesTo<EnvironmentCover>().AsSingle();
            Container.BindInstance(level.TurretView);
            Container.BindInstance(hudView);
            Container.BindInstance(pauseView);
            Container.BindInstance(resultView);
            Container.BindInstance(settingsPanelView);
            Container.BindInstance(upgradeCards);
        }

        private void BindRules(LevelConfig config)
        {
            Container.Bind<Convoy>().FromMethod(_ => new Convoy(config.Modules, config.HpFor)).AsSingle();
            Container.Bind<DamageResolver>()
                .FromMethod(ctx => new DamageResolver(ctx.Container.Resolve<Convoy>(), config.SplashDamage)).AsSingle();
            Container.BindInstance(config.Waves);
            Container.BindInstance(new Wallet(config.StartCoins));
            Container.BindInterfacesAndSelfTo<GameSession>().AsSingle();
        }

        private void BindConvoy(LevelDefinition level)
        {
            var path = level.BuildPath();
            var config = level.Config;
            Container.BindInstance(path);
            Container.Bind<ConvoyMotion>().FromInstance(new ConvoyMotion(
                ReactorContact.TravelLength(path, level.Reactor.position), path.Length / config.LeaderTravelTime, config.ModuleSpacing)).AsSingle();
            Container.BindFactory<ConvoyModuleView, ConvoyModuleView.Factory>().FromComponentInNewPrefab(modulePrefab);
            Container.BindInterfacesAndSelfTo<ConvoyController>().AsSingle();
            Container.BindExecutionOrder<ConvoyController>(-10);
        }

        private void BindTurret(LevelConfig config)
        {
            var poolSize = Mathf.CeilToInt(config.FireRate * config.ProjectileLifetime) + ProjectilePoolMargin;
            Container.BindMemoryPool<Projectile, Projectile.Pool>()
                .WithInitialSize(poolSize)
                .FromComponentInNewPrefab(projectilePrefab)
                .UnderTransform(projectileRoot);
            Container.Bind<ProjectileSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<TurretInput>().AsSingle();
            Container.Bind<TurretController>().AsSingle();
        }

        private void BindUpgrades()
        {
            UpgradesInstaller.Install(Container);
        }

        private void BindVfx()
        {
            BindBurst(hitVfx, VfxService.HitId, 8);
            BindBurst(explosionVfx, VfxService.ExplosionId, 4);
            BindBurst(muzzleVfx, VfxService.MuzzleId, 4);
            Container.BindMemoryPool<VfxPulse, VfxPulse.Pool>().WithInitialSize(1)
                .FromComponentInNewPrefab(pulseVfx).UnderTransform(vfxRoot);
            Container.BindInterfacesAndSelfTo<VfxService>().AsSingle();
        }

        private void BindFlow()
        {
            Container.BindInterfacesAndSelfTo<GameplayCoordinator>().AsSingle();
            Container.BindExecutionOrder<GameplayCoordinator>(100);
        }

        private void BindPresentation()
        {
            FeelInstaller.Install(Container);
            GameAudioInstaller.Install(Container);
            Container.BindInterfacesAndSelfTo<HudPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<SettingsPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<PausePresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<ResultDelay>().AsSingle();
            Container.BindInterfacesAndSelfTo<ResultPresenter>().AsSingle();
        }

        private void BindBurst(VfxBurst prefab, string id, int size) =>
            Container.BindMemoryPool<VfxBurst, VfxBurst.Pool>().WithId(id).WithInitialSize(size)
                .FromComponentInNewPrefab(prefab).UnderTransform(vfxRoot);
    }
}
