using UnityEngine;

namespace RoboConvoy
{
    public class HapticsService
    {
        private const float MinInterval = 0.06f;

        private readonly SettingsService _settings;
        private float _lastTime = -1f;

        public HapticsService(SettingsService settings) => _settings = settings;

        public bool IsSupported =>
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            true;
#else
            false;
#endif

        public void Pulse() => Play(HapticKind.Medium);

        public void Play(HapticKind kind)
        {
            if (!IsSupported || !_settings.HapticsEnabled || IsThrottled(kind)) return;
            _lastTime = Time.unscaledTime;
            Vibrate(kind);
        }

        private bool IsThrottled(HapticKind kind) =>
            kind != HapticKind.Heavy && kind != HapticKind.Success && Time.unscaledTime - _lastTime < MinInterval;

        private static void Vibrate(HapticKind kind)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var pattern = HapticPatterns.For(kind);
            AndroidVibrator.Vibrate(pattern.Timings, pattern.Amplitudes);
#elif UNITY_IOS && !UNITY_EDITOR
            if (kind != HapticKind.Light) Handheld.Vibrate();
#endif
        }
    }
}
