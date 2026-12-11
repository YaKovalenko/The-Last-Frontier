namespace RoboConvoy
{
    public class UpgradePrices
    {
        public const int CannonMax = 5, RocketMax = 3, TeslaMax = 3;

        private readonly UpgradeLevels _levels;
        private readonly Reactor _reactor;

        public UpgradePrices(UpgradeLevels levels, Reactor reactor)
        {
            _levels = levels;
            _reactor = reactor;
        }

        public bool IsMaxed(UpgradeKind kind) => kind switch
        {
            UpgradeKind.Cannon => _levels[kind] >= CannonMax,
            UpgradeKind.Rocket => _levels[kind] >= RocketMax,
            UpgradeKind.Tesla => _levels[kind] >= TeslaMax,
            _ => _reactor.Hp >= _reactor.MaxHp,
        };

        public int Cost(UpgradeKind kind) => kind switch
        {
            UpgradeKind.Cannon => 120 + 60 * (_levels[kind] - 1),
            UpgradeKind.Rocket => 120 + 80 * _levels[kind],
            UpgradeKind.Tesla => 160 + 80 * _levels[kind],
            _ => 100 + 50 * _levels[kind],
        };
    }
}
