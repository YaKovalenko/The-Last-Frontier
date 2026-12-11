using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Level tuning data. All values are starting hypotheses for balancing, not spec requirements.</summary>
    [CreateAssetMenu(menuName = "RoboConvoy/Level Config", fileName = "LevelConfig")]
    public sealed class LevelConfig : ScriptableObject
    {
        [SerializeField] private string displayName = "LEVEL 1";
        [SerializeField] private string title = "Desert Outpost";
        [SerializeField] private List<ModuleKind> modules = new List<ModuleKind>
        {
            ModuleKind.Standard, ModuleKind.Standard, ModuleKind.Standard, ModuleKind.WeakPoint,
            ModuleKind.Standard, ModuleKind.Standard, ModuleKind.Standard, ModuleKind.Standard,
        };

        [Header("Health / damage")]
        [Min(1)] [SerializeField] private int standardHp = 100;
        [Min(1)] [SerializeField] private int weakHp = 80;
        [Min(1)] [SerializeField] private int projectileDamage = 20;
        [Min(0)] [SerializeField] private int splashDamage = 60;

        [Header("Turret / projectile")]
        [Min(0.1f)] [SerializeField] private float fireRate = 4f;
        [Min(0.1f)] [SerializeField] private float projectileSpeed = 18f;
        [Min(0.1f)] [SerializeField] private float projectileLifetime = 2f;

        [Header("Waves / reactor")]
        [Min(1)] [SerializeField] private int waves = 3;
        [Min(0f)] [SerializeField] private float waveHpGrowth = 0.35f;
        [Min(0f)] [SerializeField] private float waveSpeedGrowth = 0.08f;
        [Min(0f)] [SerializeField] private float waveGap = 2.5f;
        [Min(1)] [SerializeField] private int reactorHp = 1000;
        [Min(1)] [SerializeField] private int reactorDamagePerModule = 250;

        [Header("Economy")]
        [Min(0)] [SerializeField] private int startCoins = 100;
        [Min(0)] [SerializeField] private int coinsPerKill = 10;
        [Min(0)] [SerializeField] private int coinsPerWeakPoint = 30;
        [Min(0)] [SerializeField] private int coinsPerWave = 60;

        [Header("Visuals")]
        [SerializeField] private DirectionalSpriteSet standardSprites;
        [SerializeField] private DirectionalSpriteSet weakPointSprites;

        [Header("Convoy")]
        [Min(0.1f)] [SerializeField] private float moduleSpacing = 0.9f;
        [Min(1f)] [SerializeField] private float leaderTravelTime = 50f;

        public string DisplayName => displayName;
        public string Title => title;
        public IReadOnlyList<ModuleKind> Modules => modules;
        public int ProjectileDamage => projectileDamage;
        public int SplashDamage => splashDamage;
        public float FireRate => fireRate;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileLifetime => projectileLifetime;
        public float ModuleSpacing => moduleSpacing;
        public float LeaderTravelTime => leaderTravelTime;

        public WavePlan Waves => new WavePlan(waves, waveHpGrowth, waveSpeedGrowth, waveGap, reactorDamagePerModule);
        public int ReactorHp => reactorHp;
        public int StartCoins => startCoins;
        public int CoinsPerKill => coinsPerKill;
        public int CoinsPerWeakPoint => coinsPerWeakPoint;
        public int CoinsPerWave => coinsPerWave;

        public int HpFor(ModuleKind kind) => kind == ModuleKind.WeakPoint ? weakHp : standardHp;

        public DirectionalSpriteSet SpritesFor(ModuleKind kind) =>
            kind == ModuleKind.WeakPoint && weakPointSprites != null ? weakPointSprites : standardSprites;

        /// <summary>Empty string when valid.</summary>
        public string Validate()
        {
            if (modules == null || modules.Count < 6 || modules.Count > 8) return "Convoy must have 6–8 modules.";
            var weak = 0;
            foreach (var m in modules) if (m == ModuleKind.WeakPoint) weak++;
            if (weak != 1) return "Convoy must contain exactly one WeakPoint.";
            if (standardHp <= 0 || weakHp <= 0) return "HP must be positive.";
            if (moduleSpacing <= 0f || leaderTravelTime <= 0f) return "Spacing and travel time must be positive.";
            return string.Empty;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            var error = Validate();
            if (error.Length > 0) Debug.LogWarning($"[LevelConfig] {name}: {error}", this);
        }
#endif
    }
}
