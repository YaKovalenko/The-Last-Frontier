using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public sealed class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private GameplayPlaceholderView placeholderView;

        public override void InstallBindings()
        {
            Container.BindInstance(placeholderView);
            Container.BindInterfacesAndSelfTo<GameplayPlaceholderPresenter>().AsSingle();
        }
    }
}
