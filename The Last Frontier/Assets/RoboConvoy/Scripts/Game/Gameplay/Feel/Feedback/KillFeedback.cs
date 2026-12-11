using System;
using Zenject;

namespace RoboConvoy
{
    public class KillFeedback : IInitializable, IDisposable
    {
        private readonly DamageResolver _damage;
        private readonly GameSession _session;
        private readonly FeelSettings _settings;
        private readonly HitStop _hitStop;
        private readonly WreckSpawner _wrecks;
        private readonly BannerPresenter _banner;
        private readonly FloatingNumbers _numbers;
        private readonly ConvoyPositions _positions;
        private int _kills;

        public KillFeedback(DamageResolver damage, GameSession session, FeelSettings settings, HitStop hitStop,
            WreckSpawner wrecks, BannerPresenter banner, FloatingNumbers numbers, ConvoyPositions positions)
        {
            _damage = damage;
            _session = session;
            _settings = settings;
            _hitStop = hitStop;
            _wrecks = wrecks;
            _banner = banner;
            _numbers = numbers;
            _positions = positions;
        }

        public void Initialize()
        {
            _damage.ModuleDestroyed += OnDestroyed;
            _damage.ChainReaction += OnChain;
        }

        public void Dispose()
        {
            _damage.ModuleDestroyed -= OnDestroyed;
            _damage.ChainReaction -= OnChain;
        }

        private void OnDestroyed(ConvoyModule module, DamageCause cause)
        {
            _kills++;
            Impact(module.Kind == ModuleKind.WeakPoint);
            _wrecks.Spawn(module.Index);
            Announce(module, cause);
        }

        private void Impact(bool weakPoint)
        {
            _settings.Shake?.Add(weakPoint ? _settings.ChainShake : _settings.KillShake);
            if (weakPoint) _hitStop.Trigger();
        }

        private void Announce(ConvoyModule module, DamageCause cause)
        {
            if (_session.Destroyed == _session.Total) _banner.Show("CONVOY DESTROYED!");
            else if (_kills >= 2 && cause == DamageCause.Splash)
                _numbers.Show(_positions.Module(module.Index), "KO!", FeelColors.Kill, 1.6f);
        }

        private void OnChain(ConvoyModule source, int hits) =>
            _banner.Show(hits > 1 ? $"CHAIN REACTION x{hits}!" : "CHAIN REACTION!");
    }
}
