using System;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Top bar: wave, kills in the wave, coins, reactor HP; first-shot hint. Event-driven, no polling.</summary>
    public sealed class HudPresenter : IInitializable, IDisposable
    {
        private readonly HudView _view;
        private readonly GameSession _session;
        private readonly TurretController _turret;
        private readonly LevelConfig _config;
        private readonly Wallet _wallet;
        private readonly Reactor _reactor;

        public HudPresenter(HudView view, GameSession session, TurretController turret, LevelConfig config,
            Wallet wallet = null, Reactor reactor = null)
        {
            _view = view;
            _session = session;
            _turret = turret;
            _config = config;
            _wallet = wallet;
            _reactor = reactor;
        }

        public void Initialize()
        {
            _view.SetLevel(_config.DisplayName);
            _view.SetProgress(0, _session.Total / _session.WaveCount);
            _view.SetWave(_session.WaveIndex, _session.WaveCount);
            _view.SetHintVisible(true);
            _session.ProgressChanged += _view.SetProgress;
            _session.WaveStarted += OnWave;
            _session.Finished += OnFinished;
            _turret.Fired += OnFirstShot;
            if (_wallet != null) { _view.SetCoins(_wallet.Coins, false); _wallet.Changed += OnCoins; }
            if (_reactor != null) { _view.SetReactor(_reactor.Hp, _reactor.MaxHp, false); _reactor.Changed += OnReactor; }
        }

        public void Dispose()
        {
            _session.ProgressChanged -= _view.SetProgress;
            _session.WaveStarted -= OnWave;
            _session.Finished -= OnFinished;
            _turret.Fired -= OnFirstShot;
            if (_wallet != null) _wallet.Changed -= OnCoins;
            if (_reactor != null) _reactor.Changed -= OnReactor;
        }

        private void OnWave(int index) => _view.SetWave(index, _session.WaveCount);
        private void OnCoins(int coins, int delta) => _view.SetCoins(coins, delta > 0);
        private void OnReactor(int hp, int max, int delta) => _view.SetReactor(hp, max, delta < 0);

        private void OnFirstShot()
        {
            _turret.Fired -= OnFirstShot;
            _view.SetHintVisible(false);
        }

        private void OnFinished(GameResult _) => _view.SetHintVisible(false);
    }
}
