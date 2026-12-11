using System;

namespace RoboConvoy
{
    /// <summary>Coins earned during one match and spent on turret upgrades.</summary>
    public sealed class Wallet
    {
        public int Coins { get; private set; }
        public event Action<int, int> Changed; // (coins, delta)

        public Wallet(int start = 0) => Coins = Math.Max(0, start);

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            Changed?.Invoke(Coins, amount);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Coins) return false;
            Coins -= amount;
            Changed?.Invoke(Coins, -amount);
            return true;
        }
    }
}
