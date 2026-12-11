using System;
using System.Collections.Generic;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Spawns module views once and keeps them in sync with ConvoyMotion. Stable indices, no re-indexing.</summary>
    public sealed class ConvoyController : IInitializable, IDisposable
    {
        private readonly Convoy _convoy;
        private readonly ConvoyMotion _motion;
        private readonly PathProvider _path;
        private readonly DamageResolver _damage;
        private readonly ConvoyModuleView.Factory _factory;
        private readonly LevelDefinition _level;
        private readonly LevelConfig _config;
        private readonly GameSession _session;
        private readonly List<ConvoyModuleView> _views = new List<ConvoyModuleView>(8);

        public ConvoyController(Convoy convoy, ConvoyMotion motion, PathProvider path, DamageResolver damage,
            ConvoyModuleView.Factory factory, LevelDefinition level, LevelConfig config, GameSession session = null)
        {
            _convoy = convoy;
            _motion = motion;
            _path = path;
            _damage = damage;
            _factory = factory;
            _level = level;
            _session = session;
            _config = config;
        }

        public IReadOnlyList<ConvoyModuleView> Views => _views;

        public void Initialize()
        {
            _level.ApplyRouteVisual(_path);
            foreach (var module in _convoy.Modules)
            {
                var view = _factory.Create();
                view.transform.SetParent(_level.ConvoyRoot, false);
                view.Init(module, _damage, _config.SpritesFor(module.Kind));
                _views.Add(view);
            }

            _damage.ModuleDamaged += OnDamaged;
            _damage.ModuleDestroyed += OnDestroyed;
            if (_session != null) { _session.ModuleEscaped += OnEscaped; _session.WaveStarted += OnWaveStarted; }
            Sync(null);
        }

        public void Dispose()
        {
            _damage.ModuleDamaged -= OnDamaged;
            _damage.ModuleDestroyed -= OnDestroyed;
            if (_session != null) { _session.ModuleEscaped -= OnEscaped; _session.WaveStarted -= OnWaveStarted; }
        }

        /// <summary>Positions alive modules and reports the ones that reached the reactor.</summary>
        public void Sync(GameSession session)
        {
            for (var i = 0; i < _views.Count; i++)
            {
                if (!_convoy[i].IsAlive) continue;
                var d = _motion.DistanceOf(i);
                _views[i].SetPose(_path.SamplePosition(d), _path.SampleTangent(d), !_motion.IsBeforeEntry(i));
                if (session != null && _motion.HasReachedEnd(i)) session.ReportReachedReactor(i);
            }
        }

        private void OnDamaged(ConvoyModule module, int amount, DamageCause cause) => _views[module.Index].Flash();
        private void OnDestroyed(ConvoyModule module, DamageCause cause) => _views[module.Index].ShowDestroyed();
        private void OnEscaped(ConvoyModule module) => _views[module.Index].ShowDestroyed();

        private void OnWaveStarted(int wave)
        {
            if (wave == 0) return;
            foreach (var module in _convoy.Modules) _views[module.Index].Init(module, _damage, _config.SpritesFor(module.Kind));
            Sync(null);
        }
    }
}
