using UnityEngine;

namespace RoboConvoy.Editor
{
    internal static class QaBalanceReport
    {
        public static void Log(LevelCatalog catalog)
        {
            foreach (var level in catalog.Levels) Log(level);
        }

        private static void Log(LevelDefinition level)
        {
            var length = level.BuildPath().Length;
            var c = level.Config;
            var hp = 0;
            foreach (var m in c.Modules) hp += c.HpFor(m);
            var speed = length / c.LeaderTravelTime;
            var lastArrival = (length + (c.Modules.Count - 1) * c.ModuleSpacing) / speed;
            Debug.Log($"[QA] {level.name}: path {length:F1}u, speed {speed:F2}u/s, last module arrives {lastArrival:F0}s, total HP {hp}, pure fire time {hp / (c.FireRate * c.ProjectileDamage):F1}s");
        }
    }
}
