using System;
using Zenject;

namespace RoboConvoy
{
    public class DamageNumbers : IInitializable, IDisposable
    {
        private const float SplashScale = 1.35f;

        private readonly DamageResolver _damage;
        private readonly FloatingNumbers _numbers;
        private readonly ConvoyPositions _positions;

        public DamageNumbers(DamageResolver damage, FloatingNumbers numbers, ConvoyPositions positions)
        {
            _damage = damage;
            _numbers = numbers;
            _positions = positions;
        }

        public void Initialize() => _damage.ModuleDamaged += OnDamaged;

        public void Dispose() => _damage.ModuleDamaged -= OnDamaged;

        private void OnDamaged(ConvoyModule module, int amount, DamageCause cause)
        {
            var splash = cause == DamageCause.Splash;
            _numbers.Show(_positions.Module(module.Index), amount.ToString(),
                splash ? FeelColors.Splash : FeelColors.Hit, splash ? SplashScale : 1f);
        }
    }
}
