using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    public class TeslaAbility : IAbility, IDisposable
    {
        private const float ArmDelay = 0.5f;
        private const float Interval = 3f;

        private readonly UpgradeLevels _levels;
        private readonly DamageResolver _damage;
        private readonly GameSession _session;
        private readonly AbilityTargets _targets;
        private float _timer;

        public TeslaAbility(UpgradeLevels levels, DamageResolver damage, GameSession session, AbilityTargets targets)
        {
            _levels = levels;
            _damage = damage;
            _session = session;
            _targets = targets;
            _levels.Raised += OnRaised;
        }

        public event Action<IReadOnlyList<int>> Zapped;

        private int Level => _levels[UpgradeKind.Tesla];
        private int Damage => 15 + 12 * Level;
        private int TargetCount => 1 + Level;

        public void Dispose() => _levels.Raised -= OnRaised;

        public void Tick(float dt)
        {
            if (_session.BetweenWaves || Level == 0) return;
            if ((_timer -= dt) <= 0f) Zap();
        }

        private void OnRaised(UpgradeKind kind)
        {
            if (kind == UpgradeKind.Tesla) _timer = ArmDelay;
        }

        private void Zap()
        {
            var targets = _targets.Front(TargetCount);
            if (targets.Count == 0) return;
            _timer = Interval;
            Zapped?.Invoke(targets);
            foreach (var i in targets) _damage.ApplyHit(i, Damage);
        }
    }
}
