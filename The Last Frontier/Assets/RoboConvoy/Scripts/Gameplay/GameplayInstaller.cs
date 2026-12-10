using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public sealed class GameplayInstaller : MonoInstaller
    {
        private const int ProjectilePoolMargin = 4;

        [SerializeField] private LevelConfig levelConfig;
        [SerializeField] private LevelDefinition levelDefinition;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private ConvoyModuleView modulePrefab;
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform projectileRoot;
        [SerializeField] private TurretView turretView;
        [SerializeField] private GameplayPlaceholderView placeholderView;

        public override void InstallBindings()
        {
            Container.BindInstance(levelConfig);
            Container.BindInstance(levelDefinition);
            Container.BindInstance(gameplayCamera);
            Container.BindInstance(turretView);
            Container.BindInstance(placeholderView);

            var path = levelDefinition.BuildPath();
            Container.BindInstance(path);
            Container.Bind<ConvoyMotion>().FromInstance(new ConvoyMotion(
                path.Length, path.Length / levelConfig.LeaderTravelTime, levelConfig.ModuleSpacing)).AsSingle();

            Container.Bind<Convoy>().FromMethod(_ => new Convoy(levelConfig.Modules, levelConfig.HpFor)).AsSingle();
            Container.Bind<DamageResolver>()
                .FromMethod(ctx => new DamageResolver(ctx.Container.Resolve<Convoy>(), levelConfig.SplashDamage)).AsSingle();
            Container.BindInterfacesAndSelfTo<GameSession>().AsSingle();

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

            Container.BindInterfacesAndSelfTo<GameplayCoordinator>().AsSingle();
            Container.BindExecutionOrder<ConvoyController>(-10);
            Container.BindExecutionOrder<GameplayCoordinator>(100);

            Container.BindInterfacesAndSelfTo<GameplayPlaceholderPresenter>().AsSingle();
        }
    }
}
