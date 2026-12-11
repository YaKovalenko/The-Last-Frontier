using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class BannerPresenter : ITickable
    {
        private const float PopTime = 0.25f;
        private const float FadeStart = 0.8f;

        private readonly FeelSettings _settings;
        private float _age = 99f;

        public BannerPresenter(FeelSettings settings) => _settings = settings;

        public void Show(string text)
        {
            if (_settings.Banner == null) return;
            _settings.BannerText.text = text;
            AudioService.Instance?.Play("sfx_banner", 0.5f, 0f, 0.3f);
            _age = 0f;
            _settings.Banner.gameObject.SetActive(true);
        }

        public void Tick()
        {
            var banner = _settings.Banner;
            if (banner == null || !banner.gameObject.activeSelf) return;
            _age += Time.unscaledDeltaTime;
            var t = _age / _settings.BannerTime;
            banner.localScale = Vector3.one * Scale(t);
            if (t >= 1f) banner.gameObject.SetActive(false);
        }

        private float Scale(float t)
        {
            var inK = PopIn.BackOut(_age / PopTime);
            var outK = t > FadeStart ? 1f - (t - FadeStart) / (1f - FadeStart) : 1f;
            return inK * Mathf.Max(outK, 0f);
        }
    }
}
