using System;

namespace RoboConvoy
{
    public class WavePlan
    {
        public int Count { get; }
        public float HpGrowth { get; }
        public float SpeedGrowth { get; }
        public float Gap { get; }

        public WavePlan(int count, float hpGrowth, float speedGrowth, float gap)
        {
            Count = Math.Max(1, count);
            HpGrowth = Math.Max(0f, hpGrowth);
            SpeedGrowth = Math.Max(0f, speedGrowth);
            Gap = Math.Max(0f, gap);
        }

        public float HpMultiplier(int wave) => 1f + HpGrowth * wave;
        public float SpeedMultiplier(int wave) => 1f + SpeedGrowth * wave;
    }
}
