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

        internal void OnModuleKilled() => AliveCount--;
    }
}
