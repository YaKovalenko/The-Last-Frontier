using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Single gameplay tick. Order: time → movement/arrival → (stage 4: input, turret, projectiles, damage) → outcome.
    /// </summary>
    public sealed class GameplayCoordinator : IInitializable, ITickable, IDisposable
    {
        private readonly GameSession _session;
        private readonly ConvoyMotion _motion;
        private readonly ConvoyController _convoy;
        private readonly SceneFlow _sceneFlow;

        public GameplayCoordinator(GameSession session, ConvoyMotion motion, ConvoyController convoy, SceneFlow sceneFlow)
        {
            _session = session;
            _motion = motion;
            _convoy = convoy;
            _sceneFlow = sceneFlow;
        }

        public void Initialize()
        {
            _sceneFlow.BeforeTransition += OnBeforeTransition;
            _session.Begin();
        }

        public void Dispose() => _sceneFlow.BeforeTransition -= OnBeforeTransition;

        public void Tick()
        {
            if (_session.State != GameState.Playing) return;

            var dt = Time.deltaTime;
            _session.AdvanceTime(dt);
            _motion.Tick(dt);
            _convoy.Sync(_session);
            _session.ResolveTick();
        }

        private void OnBeforeTransition() => _session.Pause();
    }
}
