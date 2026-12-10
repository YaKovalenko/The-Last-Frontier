using System;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Shows the actual session result; Retry/Play Again and Home are usable immediately, one transition only.</summary>
    public sealed class ResultPresenter : IInitializable, IDisposable
    {
        private readonly ResultView _view;
        private readonly GameSession _session;
        private readonly SceneFlow _sceneFlow;

        public ResultPresenter(ResultView view, GameSession session, SceneFlow sceneFlow)
        {
            _view = view;
            _session = session;
            _sceneFlow = sceneFlow;
        }

        public void Initialize()
        {
            _view.Hide();
            _session.Finished += _view.Show;
            _view.Primary.onClick.AddListener(OnPrimary);
            _view.Home.onClick.AddListener(OnHome);
        }

        public void Dispose()
        {
            _session.Finished -= _view.Show;
            if (_view == null) return;
            _view.Primary.onClick.RemoveListener(OnPrimary);
            _view.Home.onClick.RemoveListener(OnHome);
        }

        private void OnPrimary()
        {
            if (_sceneFlow.LoadGameplay()) _view.Lock();
        }

        private void OnHome()
        {
            if (_sceneFlow.LoadMainMenu()) _view.Lock();
        }
    }
}
