namespace RoboConvoy
{
    public static class HapticPatterns
    {
        public readonly struct Pattern
        {
            public readonly long[] Timings;
            public readonly int[] Amplitudes;

            public Pattern(long[] timings, int[] amplitudes)
            {
                Timings = timings;
                Amplitudes = amplitudes;
            }
        }

        public static Pattern For(HapticKind kind) => kind switch
        {
            HapticKind.Light => new Pattern(new long[] { 0, 25 }, new[] { 0, 90 }),
            HapticKind.Medium => new Pattern(new long[] { 0, 45 }, new[] { 0, 180 }),
            HapticKind.Heavy => new Pattern(new long[] { 0, 120, 60, 220 }, new[] { 0, 255, 0, 200 }),
            _ => new Pattern(new long[] { 0, 40, 70, 40 }, new[] { 0, 160, 0, 220 }),
        };
    }
}
