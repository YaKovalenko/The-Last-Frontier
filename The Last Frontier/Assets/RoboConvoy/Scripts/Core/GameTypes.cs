namespace RoboConvoy
{
    public enum GameState { Loading, Playing, Paused, Victory, Defeat }

    public enum ModuleKind { Standard, WeakPoint, Armored, Head }

    public enum Outcome { Victory, Defeat }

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

    public interface IDamageable
    {
        bool IsAlive { get; }
        void ApplyDamage(int amount);
    }

    public static class SceneNames
    {
        public const string Bootstrap = "Bootstrap";
        public const string MainMenu = "MainMenu";
        public const string Gameplay = "Gameplay";
    }
}
