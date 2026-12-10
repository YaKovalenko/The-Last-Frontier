using System;
using Zenject;

namespace RoboConvoy
{
    public sealed class MainMenuPresenter : IInitializable, IDisposable
    {
        private readonly MainMenuView _view;
        private readonly SettingsPresenter _settings;
        private readonly SceneFlow _sceneFlow;

        public MainMenuPresenter(MainMenuView view, SettingsPresenter settings, SceneFlow sceneFlow)
        {
            _view = view;
            _settings = settings;
            _sceneFlow = sceneFlow;
        }

        public void Initialize()
        {
            _view.Play.onClick.AddListener(OnPlay);
            _view.Settings.onClick.AddListener(OnSettings);
            _view.SetVisible(true);
        }

        public void Dispose()
        {
            if (_view == null) return;
            _view.Play.onClick.RemoveListener(OnPlay);
            _view.Settings.onClick.RemoveListener(OnSettings);
        }

        private void OnPlay()
        {
            if (!_sceneFlow.LoadGameplay()) return;
            _view.Play.interactable = false;
            _view.Settings.interactable = false;
        }

        private void OnSettings()
        {
            _view.SetVisible(false);
            _settings.Open(() => _view.SetVisible(true));
        }
    }
}
