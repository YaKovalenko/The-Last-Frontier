using System;
using Zenject;

namespace RoboConvoy
{
    public sealed class GameplayPlaceholderPresenter : IInitializable, IDisposable
    {
        private readonly GameplayPlaceholderView _view;
        private readonly SceneFlow _sceneFlow;
        private readonly GameSession _session;
        private readonly LevelConfig _level;

        public GameplayPlaceholderPresenter(GameplayPlaceholderView view, SceneFlow sceneFlow, GameSession session, LevelConfig level)
        {
            _view = view;
            _sceneFlow = sceneFlow;
            _session = session;
            _level = level;
        }

        public void Initialize()
        {
            _view.Home.onClick.AddListener(OnHome);
            _view.Retry.onClick.AddListener(OnRetry);
            _session.Finished += OnFinished;
            _view.Status.text = string.Empty;
        }

        public void Dispose()
        {
            _session.Finished -= OnFinished;
            if (_view == null) return;
            _view.Home.onClick.RemoveListener(OnHome);
            _view.Retry.onClick.RemoveListener(OnRetry);
        }


        private void OnFinished(GameResult r) =>
            _view.Status.text = $"{(r.Outcome == Outcome.Victory ? "VICTORY!" : "DEFEAT!")}\n{r.Destroyed} / {r.Total}  ·  {r.ElapsedSeconds:0.0}s";

        private void OnRetry() => Lock(_sceneFlow.LoadGameplay());
        private void OnHome() => Lock(_sceneFlow.LoadMainMenu());

        private void Lock(bool started)
        {
            if (!started) return;
            _view.Home.interactable = false;
            _view.Retry.interactable = false;
        }
    }
}
