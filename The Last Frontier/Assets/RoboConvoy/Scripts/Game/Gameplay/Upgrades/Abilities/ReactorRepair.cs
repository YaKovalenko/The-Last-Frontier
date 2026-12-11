using System;
using UnityEngine;

namespace RoboConvoy
{
    public class ReactorRepair : IDisposable
    {
        private const float Share = 0.3f;

        private readonly UpgradeLevels _levels;
        private readonly Reactor _reactor;

        public ReactorRepair(UpgradeLevels levels, Reactor reactor)
        {
            _levels = levels;
            _reactor = reactor;
            _levels.Raised += OnRaised;
        }

        public event Action<int> Repaired;

        public void Dispose() => _levels.Raised -= OnRaised;

        private void OnRaised(UpgradeKind kind)
        {
            if (kind != UpgradeKind.Repair) return;
            var amount = Mathf.RoundToInt(_reactor.MaxHp * Share);
            _reactor.Repair(amount);
            Repaired?.Invoke(amount);
        }
    }
}
