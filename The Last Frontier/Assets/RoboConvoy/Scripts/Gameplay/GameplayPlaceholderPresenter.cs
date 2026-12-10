using System;
using Zenject;

namespace RoboConvoy
{
    public sealed class GameplayPlaceholderPresenter : IInitializable, IDisposable
    {
        private readonly GameplayPlaceholderView _view;
        private readonly SceneFlow _sceneFlow;

        public GameplayPlaceholderPresenter(GameplayPlaceholderView view, SceneFlow sceneFlow)
        {
            _view = view;
            _sceneFlow = sceneFlow;
        }

        public void Initialize() => _view.Home.onClick.AddListener(OnHome);

        public void Dispose()
        {
            if (_view != null) _view.Home.onClick.RemoveListener(OnHome);
        }

        private void OnHome()
        {
            if (_sceneFlow.LoadMainMenu()) _view.Home.interactable = false;
        }
    }
}
