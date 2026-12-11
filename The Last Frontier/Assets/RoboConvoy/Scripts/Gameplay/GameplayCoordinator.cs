using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// The only gameplay tick. Order per frame:
    /// input → turret (aim/fire) → convoy movement/arrival → physics sync → projectiles (damage) → outcome.
    /// </summary>
    public sealed class GameplayCoordinator : IInitializable, ITickable, IDisposable
    {
        private readonly GameSession _session;
        private readonly ConvoyMotion _motion;
        private readonly ConvoyController _convoy;
        private readonly TurretInput _input;
        private readonly TurretController _turret;
        private readonly ProjectileSystem _projectiles;
        private readonly SceneFlow _sceneFlow;
        private readonly UpgradeService _upgrades;
        private bool _leaving;

        public GameplayCoordinator(GameSession session, ConvoyMotion motion, ConvoyController convoy,
            TurretInput input, TurretController turret, ProjectileSystem projectiles, SceneFlow sceneFlow, UpgradeService upgrades = null)
        {
            _session = session;
            _motion = motion;
            _convoy = convoy;
            _input = input;
            _turret = turret;
            _projectiles = projectiles;
            _sceneFlow = sceneFlow;
            _upgrades = upgrades;
        }

        public void Initialize()
        {
            _sceneFlow.BeforeTransition += OnBeforeTransition;
            _session.StateChanged += OnStateChanged;
            _session.Begin();
        }

        public void Dispose()
        {
            _sceneFlow.BeforeTransition -= OnBeforeTransition;
            _session.StateChanged -= OnStateChanged;
        }

        public void Tick()
        {
            if (_leaving || _session.State != GameState.Playing) return;

            var dt = Time.deltaTime;
            _session.AdvanceTime(dt);

            _input.Poll();
            _turret.Tick(dt);

            _motion.Tick(dt);
            _convoy.Sync(_session);

            Physics2D.SyncTransforms();
            _projectiles.Tick(dt);
            _upgrades?.Tick(dt);

            _session.ResolveTick();
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Playing) return;
            // Pause / result: drop the hold so Resume needs a fresh press; stop aim visuals.
            _input.Reset();
            _turret.Stop();
            if (_session.IsFinished) _projectiles.Clear();
        }

        // Scene is about to be replaced: stop simulating and firing without changing the visible state.
        private void OnBeforeTransition()
        {
            _leaving = true;
            _input.Reset();
            _turret.Stop();
            _projectiles.Clear();
        }
    }
}
