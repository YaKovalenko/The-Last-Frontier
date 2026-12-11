namespace RoboConvoy
{
    public readonly struct GameResult
    {
        public readonly Outcome Outcome;
        public readonly int Destroyed;
        public readonly int Total;
        public readonly float ElapsedSeconds;

        public GameResult(Outcome outcome, int destroyed, int total, float elapsedSeconds)
        {
            Outcome = outcome;
            Destroyed = destroyed;
            Total = total;
            ElapsedSeconds = elapsedSeconds;
        }
    }
}
