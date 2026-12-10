using System;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Shows the actual session result; replay/home are usable immediately, one transition only.</summary>
    public sealed class ResultPresenter : IInitializable, IDisposable
    {
        private readonly ResultView _view;
        private readonly GameSession _session;
        private readonly SceneFlow _sceneFlow;
        private readonly SettingsPresenter _settings;

        public ResultPresenter(ResultView view, GameSession session, SceneFlow sceneFlow, SettingsPresenter settings)
        {
            _view = view;
            _session = session;
            _sceneFlow = sceneFlow;
            _settings = settings;
        }

        public void Initialize()
        {
            _view.Hide();
            _session.Finished += _view.Show;
            foreach (var b in _view.ReplayButtons) b.onClick.AddListener(OnReplay);
            foreach (var b in _view.HomeButtons) b.onClick.AddListener(OnHome);
            if (_view.Settings != null) _view.Settings.onClick.AddListener(OnSettings);
        }

        public void Dispose()
        {
            _session.Finished -= _view.Show;
            if (_view == null) return;
            foreach (var b in _view.ReplayButtons) b.onClick.RemoveListener(OnReplay);
            foreach (var b in _view.HomeButtons) b.onClick.RemoveListener(OnHome);
            if (_view.Settings != null) _view.Settings.onClick.RemoveListener(OnSettings);
        }

        private void OnReplay()
        {
            if (_sceneFlow.LoadGameplay()) _view.Lock();
        }

        private void OnHome()
        {
            if (_sceneFlow.LoadMainMenu()) _view.Lock();
        }

        private void OnSettings()
        {
            if (_sceneFlow.IsLoading) return;
            _view.SetVisible(false);
            _settings.Open(() => _view.SetVisible(true));
        }
    }
}
