using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public sealed class GameplayInstaller : MonoInstaller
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
            var selection = Container.Resolve<LevelSelection>();
            Container.BindInstance(levelCatalog);
            var levelDefinition = Instantiate(levelCatalog.Get(selection.Index), levelRoot);
            levelDefinition.name = "Level";
            var levelConfig = levelDefinition.Config;
            var turretView = levelDefinition.TurretView;

            Container.BindInstance(levelConfig);
            Container.BindInstance(levelDefinition);
            Container.BindInstance(gameplayCamera);
            Container.BindInstance(turretView);
            Container.BindInstance(hudView);
            Container.BindInstance(pauseView);
            Container.BindInstance(resultView);
            Container.BindInstance(settingsPanelView);

            var path = levelDefinition.BuildPath();
            Container.BindInstance(path);
            Container.Bind<ConvoyMotion>().FromInstance(new ConvoyMotion(
                path.Length, path.Length / levelConfig.LeaderTravelTime, levelConfig.ModuleSpacing)).AsSingle();

            Container.Bind<Convoy>().FromMethod(_ => new Convoy(levelConfig.Modules, levelConfig.HpFor)).AsSingle();
            Container.Bind<DamageResolver>()
                .FromMethod(ctx => new DamageResolver(ctx.Container.Resolve<Convoy>(), levelConfig.SplashDamage)).AsSingle();
            Container.BindInstance(new Reactor(levelConfig.ReactorHp));
            Container.BindInstance(levelConfig.Waves);
            Container.BindInstance(new Wallet(levelConfig.StartCoins));
            Container.BindInterfacesAndSelfTo<GameSession>().AsSingle();
            Container.BindInterfacesAndSelfTo<UpgradeService>().AsSingle();
            Container.BindInstance(upgradeCards);
            Container.BindInterfacesAndSelfTo<UpgradeBarPresenter>().AsSingle();
            Container.BindInterfacesTo<GameAudio>().AsSingle();

            Container.BindFactory<ConvoyModuleView, ConvoyModuleView.Factory>().FromComponentInNewPrefab(modulePrefab);
            Container.BindInterfacesAndSelfTo<ConvoyController>().AsSingle();

            var poolSize = Mathf.CeilToInt(levelConfig.FireRate * levelConfig.ProjectileLifetime) + ProjectilePoolMargin;
            Container.BindMemoryPool<Projectile, Projectile.Pool>()
                .WithInitialSize(poolSize)
                .FromComponentInNewPrefab(projectilePrefab)
                .UnderTransform(projectileRoot);
            Container.Bind<ProjectileSystem>().AsSingle();

            Container.BindInterfacesAndSelfTo<TurretInput>().AsSingle();
            Container.Bind<TurretController>().AsSingle();

            BindBurst(hitVfx, VfxService.HitId, 8);
            BindBurst(explosionVfx, VfxService.ExplosionId, 4);
            BindBurst(muzzleVfx, VfxService.MuzzleId, 4);
            Container.BindMemoryPool<VfxPulse, VfxPulse.Pool>().WithInitialSize(1)
                .FromComponentInNewPrefab(pulseVfx).UnderTransform(vfxRoot);
            Container.BindInterfacesAndSelfTo<VfxService>().AsSingle();

            Container.BindInterfacesAndSelfTo<GameplayCoordinator>().AsSingle();
            Container.BindExecutionOrder<ConvoyController>(-10);
            Container.BindExecutionOrder<GameplayCoordinator>(100);

            Container.BindInterfacesAndSelfTo<HudPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<SettingsPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<PausePresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<ResultPresenter>().AsSingle();
        }

        private void BindBurst(VfxBurst prefab, string id, int size) =>
            Container.BindMemoryPool<VfxBurst, VfxBurst.Pool>().WithId(id).WithInitialSize(size)
                .FromComponentInNewPrefab(prefab).UnderTransform(vfxRoot);
    }
}
