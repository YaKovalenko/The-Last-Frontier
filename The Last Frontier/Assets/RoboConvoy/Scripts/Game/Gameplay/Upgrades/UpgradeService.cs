using System;
using UnityEngine;

namespace RoboConvoy
{
    public class UpgradeService : IDisposable
    {
        private readonly UpgradeLevels _levels;
        private readonly UpgradePrices _prices;
        private readonly Wallet _wallet;
        private readonly Reactor _reactor;
        private readonly GameSession _session;

        public UpgradeService(UpgradeLevels levels, UpgradePrices prices, Wallet wallet, Reactor reactor, GameSession session)
        {
            _levels = levels;
            _prices = prices;
            _wallet = wallet;
            _reactor = reactor;
            _session = session;
            _wallet.Changed += OnWalletChanged;
            _reactor.Changed += OnReactorChanged;
        }

        public event Action Changed;

        public void Dispose()
        {
            _wallet.Changed -= OnWalletChanged;
            _reactor.Changed -= OnReactorChanged;
        }

        public int Level(UpgradeKind kind) => _levels[kind];

        public bool IsMaxed(UpgradeKind kind) => _prices.IsMaxed(kind);

        public int Cost(UpgradeKind kind) => _prices.Cost(kind);

        public bool CanBuy(UpgradeKind kind) => !IsMaxed(kind) && _wallet.Coins >= Cost(kind) && !_session.IsFinished;

        public bool TryBuy(UpgradeKind kind)
        {
            if (!CanBuy(kind) || !_wallet.TrySpend(Cost(kind))) return false;
            _levels.Raise(kind);
            Changed?.Invoke();
            return true;
        }

        public int CannonDamage(int baseDamage) => Mathf.RoundToInt(baseDamage * (1f + 0.3f * (_levels[UpgradeKind.Cannon] - 1)));

        private void OnWalletChanged(int _, int __) => Changed?.Invoke();

        private void OnReactorChanged(int _, int __, int ___) => Changed?.Invoke();
    }
}
