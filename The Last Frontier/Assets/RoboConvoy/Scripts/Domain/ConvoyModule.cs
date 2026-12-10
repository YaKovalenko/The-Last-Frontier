namespace RoboConvoy
{
    /// <summary>Domain state of one independently damageable convoy module. Index is stable for the whole match.</summary>
    public sealed class ConvoyModule
    {
        public int Index { get; }
        public ModuleKind Kind { get; }
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public bool IsAlive => Hp > 0;

        public ConvoyModule(int index, ModuleKind kind, int maxHp)
        {
            Index = index;
            Kind = kind;
            MaxHp = maxHp;
            Hp = maxHp;
        }

        /// <summary>Clamps HP. Returns true only on the call that kills the module.</summary>
        internal bool TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0) return false;
            Hp = amount >= Hp ? 0 : Hp - amount;
            return Hp == 0;
        }
    }
}
