using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Pause flow: HUD button or app background → Paused (timeScale 0, input dropped by coordinator).
    /// Resume never happens automatically. Settings opened from pause keeps the simulation frozen.
    /// </summary>
    public sealed class PausePresenter : IInitializable, IDisposable
    {
        private readonly PauseView _view;
        private readonly HudView _hud;
        private readonly GameSession _session;
        private readonly SettingsPresenter _settings;
        private readonly SceneFlow _sceneFlow;
        private readonly AppBootstrap _app;

        public PausePresenter(PauseView view, HudView hud, GameSession session, SettingsPresenter settings,
            SceneFlow sceneFlow, AppBootstrap app)
        {
            _view = view;
            _hud = hud;
            _session = session;
            _settings = settings;
            _sceneFlow = sceneFlow;
            _app = app;
        }

        public void Initialize()
        {
            _view.SetVisible(false);
            _hud.Pause.onClick.AddListener(_session.Pause);
            _view.Resume.onClick.AddListener(OnResume);
            _view.Restart.onClick.AddListener(OnRestart);
            _view.Settings.onClick.AddListener(OnSettings);
            _view.Home.onClick.AddListener(OnHome);
            _session.StateChanged += OnStateChanged;
            _app.WentToBackground += _session.Pause;
        }

        public void Dispose()
        {
            _session.StateChanged -= OnStateChanged;
            _app.WentToBackground -= _session.Pause;
            if (_hud != null) _hud.Pause.onClick.RemoveListener(_session.Pause);
            if (_view == null) return;
            _view.Resume.onClick.RemoveListener(OnResume);
            _view.Restart.onClick.RemoveListener(OnRestart);
            _view.Settings.onClick.RemoveListener(OnSettings);
            _view.Home.onClick.RemoveListener(OnHome);
        }

        private void OnStateChanged(GameState state)
        {
            _hud.Pause.interactable = state == GameState.Playing;
            if (state == GameState.Paused)
            {
                Time.timeScale = 0f;
                _view.SetInteractable(true);
                _view.SetVisible(!_settings.IsOpen);
            }
            else
            {
                Time.timeScale = 1f;
                _view.SetVisible(false);
            }
        }

        private void OnResume()
        {
            if (_sceneFlow.IsLoading) return;
            _session.Resume();
        }

        private void OnSettings()
        {
            _view.SetVisible(false);
            _settings.Open(() =>
            {
                if (_session.State == GameState.Paused) _view.SetVisible(true);
            });
        }

        private void OnRestart()
        {
            if (_sceneFlow.LoadGameplay()) _view.SetInteractable(false);
        }

        private void OnHome()
        {
            if (_sceneFlow.LoadMainMenu()) _view.SetInteractable(false);
        }
    }
}
