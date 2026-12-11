using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    public class UpgradeLevels
    {
        private readonly Dictionary<UpgradeKind, int> _levels = new Dictionary<UpgradeKind, int>
        {
            { UpgradeKind.Cannon, 1 }, { UpgradeKind.Rocket, 0 }, { UpgradeKind.Tesla, 0 }, { UpgradeKind.Repair, 0 },
        };

        public event Action<UpgradeKind> Raised;

        public int this[UpgradeKind kind] => _levels[kind];

        public void Raise(UpgradeKind kind)
        {
            _levels[kind]++;
            Raised?.Invoke(kind);
        }
    }
}
