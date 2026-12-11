using System;

namespace RoboConvoy
{
    /// <summary>Reactor health. Every module that reaches it deals damage; at 0 the match is lost.</summary>
    public sealed class Reactor
    {
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public bool IsDestroyed => Hp <= 0;

        /// <summary>(hp, maxHp, delta)</summary>
        public event Action<int, int, int> Changed;

        public Reactor(int maxHp)
        {
            MaxHp = Math.Max(1, maxHp);
            Hp = MaxHp;
        }

        public void Damage(int amount)
        {
            if (amount <= 0 || IsDestroyed) return;
            var before = Hp;
            Hp = Math.Max(0, Hp - amount);
            Changed?.Invoke(Hp, MaxHp, Hp - before);
        }

        public void Repair(int amount)
        {
            if (amount <= 0 || IsDestroyed) return;
            var before = Hp;
            Hp = Math.Min(MaxHp, Hp + amount);
            if (Hp != before) Changed?.Invoke(Hp, MaxHp, Hp - before);
        }
    }
}
