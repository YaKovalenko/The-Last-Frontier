using System;
using Zenject;

namespace RoboConvoy
{
    public class WaveBanners : IInitializable, IDisposable
    {
        private readonly GameSession _session;
        private readonly BannerPresenter _banner;

        public WaveBanners(GameSession session, BannerPresenter banner)
        {
            _session = session;
            _banner = banner;
        }

        public void Initialize()
        {
            _banner.Show("DEFEND THE REACTOR!");
            _session.WaveStarted += OnWaveStarted;
        }

        public void Dispose() => _session.WaveStarted -= OnWaveStarted;

        private void OnWaveStarted(int wave)
        {
            if (wave == 0) return;
            _banner.Show(wave + 1 == _session.WaveCount ? "FINAL WAVE!" : $"WAVE {wave + 1}!");
        }
    }
}
