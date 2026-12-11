namespace RoboConvoy
{
    public class UpgradePrices
    {
        public const int CannonMax = 5, RocketMax = 3, TeslaMax = 3;

        private readonly UpgradeLevels _levels;
        public UpgradePrices(UpgradeLevels levels) => _levels = levels;

        public bool IsMaxed(UpgradeKind kind) => kind switch
        {
            UpgradeKind.Cannon => _levels[kind] >= CannonMax,
            UpgradeKind.Rocket => _levels[kind] >= RocketMax,
            _ => _levels[kind] >= TeslaMax,
        };

        public int Cost(UpgradeKind kind) => kind switch
        {
            UpgradeKind.Cannon => 120 + 60 * (_levels[kind] - 1),
            UpgradeKind.Rocket => 120 + 80 * _levels[kind],
            _ => 160 + 80 * _levels[kind],
        };
    }
}
