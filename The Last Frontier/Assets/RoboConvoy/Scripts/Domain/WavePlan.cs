using System;

namespace RoboConvoy
{
    /// <summary>How many convoys a level sends and how each next one gets tougher.</summary>
    public sealed class WavePlan
    {
        public int Count { get; }
        public float HpGrowth { get; }
        public float SpeedGrowth { get; }
        public float Gap { get; }
        public int ReactorDamagePerModule { get; }

        public WavePlan(int count, float hpGrowth, float speedGrowth, float gap, int reactorDamagePerModule)
        {
            Count = Math.Max(1, count);
            HpGrowth = Math.Max(0f, hpGrowth);
            SpeedGrowth = Math.Max(0f, speedGrowth);
            Gap = Math.Max(0f, gap);
            ReactorDamagePerModule = Math.Max(1, reactorDamagePerModule);
        }

        public float HpMultiplier(int wave) => 1f + HpGrowth * wave;
        public float SpeedMultiplier(int wave) => 1f + SpeedGrowth * wave;
    }
}
