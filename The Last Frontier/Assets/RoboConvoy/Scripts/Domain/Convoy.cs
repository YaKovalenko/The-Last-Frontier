using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    /// <summary>Ordered, never re-indexed list of modules plus alive counter.</summary>
    public sealed class Convoy
    {
        private readonly ConvoyModule[] _modules;

        public IReadOnlyList<ConvoyModule> Modules => _modules;
        public int Total => _modules.Length;
        public int AliveCount { get; private set; }
        public int DestroyedCount => Total - AliveCount;
        public int KilledCount { get; private set; }
        public int EscapedCount { get; private set; }

        public Convoy(IReadOnlyList<ModuleKind> kinds, Func<ModuleKind, int> hpForKind)
        {
            _modules = new ConvoyModule[kinds.Count];
            for (var i = 0; i < kinds.Count; i++)
                _modules[i] = new ConvoyModule(i, kinds[i], hpForKind(kinds[i]));
            AliveCount = _modules.Length;
        }

        public ConvoyModule this[int index] => _modules[index];

        public bool TryGet(int index, out ConvoyModule module)
        {
            module = index >= 0 && index < _modules.Length ? _modules[index] : null;
            return module != null;
        }

        internal void OnModuleKilled() { AliveCount--; KilledCount++; }

        /// <summary>Alive module leaves through the reactor. Returns false if it was not alive.</summary>
        public bool Escape(int index)
        {
            if (!TryGet(index, out var m) || !m.IsAlive) return false;
            m.Escape();
            AliveCount--;
            EscapedCount++;
            return true;
        }

        /// <summary>Same modules come back for the next wave with new HP.</summary>
        public void Revive(Func<ModuleKind, int> hpForKind)
        {
            foreach (var m in _modules) m.Revive(hpForKind(m.Kind));
            AliveCount = _modules.Length;
            KilledCount = 0;
            EscapedCount = 0;
        }
    }
}
