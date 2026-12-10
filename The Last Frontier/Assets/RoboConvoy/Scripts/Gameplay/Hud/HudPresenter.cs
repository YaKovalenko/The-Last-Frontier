using System;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Top bar (level, destroyed/total) and the first-shot tutorial hint. Event-driven, no polling.</summary>
    public sealed class HudPresenter : IInitializable, IDisposable
    {
        private readonly HudView _view;
        private readonly GameSession _session;
        private readonly TurretController _turret;
        private readonly LevelConfig _config;

        public HudPresenter(HudView view, GameSession session, TurretController turret, LevelConfig config)
        {
            _view = view;
            _session = session;
            _turret = turret;
            _config = config;
        }

        public void Initialize()
        {
            _view.SetLevel(_config.DisplayName);
            _view.SetProgress(_session.Destroyed, _session.Total);
            _view.SetHintVisible(true);
            _session.ProgressChanged += _view.SetProgress;
            _session.Finished += OnFinished;
            _turret.Fired += OnFirstShot;
        }

        public void Dispose()
        {
            _session.ProgressChanged -= _view.SetProgress;
            _session.Finished -= OnFinished;
            _turret.Fired -= OnFirstShot;
        }

        private void OnFirstShot()
        {
            _turret.Fired -= OnFirstShot;
            _view.SetHintVisible(false);
        }

        private void OnFinished(GameResult _) => _view.SetHintVisible(false);
    }
}
