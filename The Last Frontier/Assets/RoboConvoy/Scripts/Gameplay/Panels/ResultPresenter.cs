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
        private readonly LevelSelection _selection;
        private readonly LevelCatalog _catalog;

        public ResultPresenter(ResultView view, GameSession session, SceneFlow sceneFlow, SettingsPresenter settings,
            LevelSelection selection, LevelCatalog catalog)
        {
            _view = view;
            _session = session;
            _sceneFlow = sceneFlow;
            _settings = settings;
            _selection = selection;
            _catalog = catalog;
        }

        public void Initialize()
        {
            _view.Hide();
            _session.Finished += _view.Show;
            foreach (var b in _view.ReplayButtons) b.onClick.AddListener(OnReplay);
            foreach (var b in _view.HomeButtons) b.onClick.AddListener(OnHome);
            if (_view.Settings != null) _view.Settings.onClick.AddListener(OnSettings);
            if (_view.Next != null) _view.Next.onClick.AddListener(OnNext);
        }

        public void Dispose()
        {
            _session.Finished -= _view.Show;
            if (_view == null) return;
            foreach (var b in _view.ReplayButtons) b.onClick.RemoveListener(OnReplay);
            foreach (var b in _view.HomeButtons) b.onClick.RemoveListener(OnHome);
            if (_view.Settings != null) _view.Settings.onClick.RemoveListener(OnSettings);
            if (_view.Next != null) _view.Next.onClick.RemoveListener(OnNext);
        }

        private void OnReplay()
        {
            if (_sceneFlow.LoadGameplay()) _view.Lock();
        }

        /// <summary>Victory "play": next level from the catalog (wraps to the first after the last).</summary>
        private void OnNext()
        {
            if (_sceneFlow.IsLoading) return;
            _selection.Advance(_catalog.Count);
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
