using System;
using System.Collections.Generic;

namespace RoboConvoy
{
    public enum DamageCause { Projectile, Splash }

    public class DamageResolver
    {
        private readonly Convoy _convoy;
        private readonly int _splashDamage;
        private readonly Queue<ConvoyModule> _killed = new Queue<ConvoyModule>(4);

        public event Action<ConvoyModule, int, DamageCause> ModuleDamaged;
        public event Action<ConvoyModule, DamageCause> ModuleDestroyed;
        public event Action<ConvoyModule, int> ChainReaction;

        public DamageResolver(Convoy convoy, int splashDamage)
        {
            _convoy = convoy;
            _splashDamage = splashDamage;
        }

        public bool ApplyHit(int index, int amount)
        {
            if (!_convoy.TryGet(index, out var target) || !target.IsAlive) return false;

            Damage(target, amount, DamageCause.Projectile);
            ResolveChains();
            return true;
        }

        private void ResolveChains()
        {
            while (_killed.Count > 0)
            {
                var dead = _killed.Dequeue();
                if (dead.Kind == ModuleKind.WeakPoint) Explode(dead);
            }
        }

        private void Explode(ConvoyModule dead)
        {
            var hits = SplashNeighbour(dead.Index - 1) + SplashNeighbour(dead.Index + 1);
            ChainReaction?.Invoke(dead, hits);
        }

        private int SplashNeighbour(int index)
        {
            if (!_convoy.TryGet(index, out var n) || !n.IsAlive) return 0;
            Damage(n, _splashDamage, DamageCause.Splash);
            return 1;
        }

        private void Damage(ConvoyModule module, int amount, DamageCause cause)
        {
            var killed = module.TakeDamage(amount);
            ModuleDamaged?.Invoke(module, amount, cause);
            if (!killed) return;

            _convoy.OnModuleKilled();
            _killed.Enqueue(module);
            ModuleDestroyed?.Invoke(module, cause);
        }
    }
}
