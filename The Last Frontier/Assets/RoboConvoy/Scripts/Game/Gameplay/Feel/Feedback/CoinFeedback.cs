using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class CoinFeedback : IInitializable, IDisposable
    {
        private readonly Wallet _wallet;
        private readonly DamageResolver _damage;
        private readonly FeelSettings _settings;
        private readonly FlipbookPlayer _flipbooks;
        private readonly FloatingNumbers _numbers;
        private readonly ConvoyPositions _positions;
        private Vector2 _lastKillAt;

        public CoinFeedback(Wallet wallet, DamageResolver damage, FeelSettings settings, FlipbookPlayer flipbooks,
            FloatingNumbers numbers, ConvoyPositions positions)
        {
            _wallet = wallet;
            _damage = damage;
            _settings = settings;
            _flipbooks = flipbooks;
            _numbers = numbers;
            _positions = positions;
        }

        public void Initialize()
        {
            _damage.ModuleDestroyed += OnDestroyed;
            _wallet.Changed += OnCoins;
        }

        public void Dispose()
        {
            _damage.ModuleDestroyed -= OnDestroyed;
            _wallet.Changed -= OnCoins;
        }

        private void OnDestroyed(ConvoyModule module, DamageCause cause) => _lastKillAt = _positions.Module(module.Index);

        private void OnCoins(int coins, int delta)
        {
            if (delta <= 0) return;
            if (_settings.CoinPop != null)
                _flipbooks.Play("CoinPop", new[] { _settings.CoinPop }, _lastKillAt + Vector2.up * 0.3f, 0.7f, 0.7f, Vector2.up * 1.2f);
            _numbers.Show(_lastKillAt + Vector2.up * 0.5f, $"+{delta}", FeelColors.Coin, 0.9f);
        }
    }
}
