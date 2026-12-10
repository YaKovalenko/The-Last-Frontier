using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Platform haptics adapter. No-op where unsupported (Editor, WebGL).</summary>
    public sealed class HapticsService
    {
        private readonly SettingsService _settings;

        public HapticsService(SettingsService settings) => _settings = settings;

        public bool IsSupported =>
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            true;
#else
            false;
#endif

        public void Pulse()
        {
            if (!IsSupported || !_settings.HapticsEnabled) return;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }
}
