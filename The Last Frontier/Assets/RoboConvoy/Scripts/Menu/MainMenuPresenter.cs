using System;
using Zenject;

namespace RoboConvoy
{
    public sealed class MainMenuPresenter : IInitializable, IDisposable
    {
        private readonly MainMenuView _view;
        private readonly SettingsPresenter _settings;
        private readonly SceneFlow _sceneFlow;
        private readonly LevelSelection _selection;
        private readonly LevelCatalog _catalog;

        public MainMenuPresenter(MainMenuView view, SettingsPresenter settings, SceneFlow sceneFlow,
            LevelSelection selection, LevelCatalog catalog)
        {
            _selection = selection;
            _catalog = catalog;
            _view = view;
            _settings = settings;
            _sceneFlow = sceneFlow;
        }

        public void Initialize()
        {
            _view.Play.onClick.AddListener(OnPlay);
            _view.Settings.onClick.AddListener(OnSettings);
            if (_view.PrevLevel != null) _view.PrevLevel.onClick.AddListener(OnPrev);
            if (_view.NextLevel != null) _view.NextLevel.onClick.AddListener(OnNext);
            if (_catalog.Count > 0 && _selection.Index >= _catalog.Count) _selection.Select(0);
            ShowLevel();
            _view.SetVisible(true);
        }

        public void Dispose()
        {
            if (_view == null) return;
            _view.Play.onClick.RemoveListener(OnPlay);
            _view.Settings.onClick.RemoveListener(OnSettings);
            if (_view.PrevLevel != null) _view.PrevLevel.onClick.RemoveListener(OnPrev);
            if (_view.NextLevel != null) _view.NextLevel.onClick.RemoveListener(OnNext);
        }

        private void OnPlay()
        {
            if (!_sceneFlow.LoadGameplay()) return;
            _view.Play.interactable = false;
            _view.Settings.interactable = false;
        }

        private void OnPrev()
        {
            _selection.Select((_selection.Index - 1 + _catalog.Count) % _catalog.Count);
            ShowLevel();
        }

        private void OnNext()
        {
            _selection.Advance(_catalog.Count);
            ShowLevel();
        }

        private void ShowLevel()
        {
            var level = _catalog.Get(_selection.Index);
            var title = level != null && level.Config != null ? level.Config.Title : "";
            _view.SetLevel(_selection.Index + 1, _catalog.Count, title);
        }

        private void OnSettings()
        {
            _view.SetVisible(false);
            _settings.Open(() => _view.SetVisible(true));
        }
    }
}
