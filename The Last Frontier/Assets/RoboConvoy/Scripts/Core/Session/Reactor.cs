using System;

namespace RoboConvoy
{
    public class Reactor
    {
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public bool IsDestroyed => Hp <= 0;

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
