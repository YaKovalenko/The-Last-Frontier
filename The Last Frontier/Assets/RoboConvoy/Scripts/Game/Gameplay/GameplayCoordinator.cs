using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class GameplayCoordinator : IInitializable, ITickable, IDisposable
    {
        private readonly GameSession _session;
        private readonly ConvoyMotion _motion;
        private readonly ConvoyController _convoy;
        private readonly TurretInput _input;
        private readonly TurretController _turret;
        private readonly ProjectileSystem _projectiles;
        private readonly SceneFlow _sceneFlow;
        private readonly List<IAbility> _abilities;
        private bool _leaving;

        public GameplayCoordinator(GameSession session, ConvoyMotion motion, ConvoyController convoy,
            TurretInput input, TurretController turret, ProjectileSystem projectiles, SceneFlow sceneFlow, List<IAbility> abilities)
        {
            _session = session;
            _motion = motion;
            _convoy = convoy;
            _input = input;
            _turret = turret;
            _projectiles = projectiles;
            _sceneFlow = sceneFlow;
            _abilities = abilities;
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
            Aim(dt);
            Move(dt);
            Resolve(dt);
        }

        private void Aim(float dt)
        {
            _input.Poll();
            _turret.Tick(dt);
        }

        private void Move(float dt)
        {
            _motion.Tick(dt);
            _convoy.Sync(_session);
            Physics2D.SyncTransforms();
        }

        private void Resolve(float dt)
        {
            _projectiles.Tick(dt);
            foreach (var ability in _abilities) ability.Tick(dt);
            _session.ResolveTick();
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Playing) return;
            _input.Reset();
            _turret.Stop();
            if (_session.IsFinished) _projectiles.Clear();
        }

        private void OnBeforeTransition()
        {
            _leaving = true;
            _input.Reset();
            _turret.Stop();
            _projectiles.Clear();
        }
    }
}
