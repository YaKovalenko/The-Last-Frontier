using System;

namespace RoboConvoy
{
    public class CoinRewards : IDisposable
    {
        private readonly Wallet _wallet;
        private readonly DamageResolver _damage;
        private readonly GameSession _session;
        private readonly LevelConfig _config;

        public CoinRewards(Wallet wallet, DamageResolver damage, GameSession session, LevelConfig config)
        {
            _wallet = wallet;
            _damage = damage;
            _session = session;
            _config = config;
            _damage.ModuleDestroyed += OnDestroyed;
            _session.WaveCleared += OnWaveCleared;
        }

        public void Dispose()
        {
            _damage.ModuleDestroyed -= OnDestroyed;
            _session.WaveCleared -= OnWaveCleared;
        }

        private void OnDestroyed(ConvoyModule m, DamageCause _) =>
            _wallet.Add(m.Kind == ModuleKind.WeakPoint ? _config.CoinsPerWeakPoint : _config.CoinsPerKill);

        private void OnWaveCleared(int _) => _wallet.Add(_config.CoinsPerWave);
    }
}
