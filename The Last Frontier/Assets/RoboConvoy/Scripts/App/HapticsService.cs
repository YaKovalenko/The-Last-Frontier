using UnityEngine;

namespace RoboConvoy
{
    public enum HapticKind { Light, Medium, Heavy, Success }

    /// <summary>
    /// Platform haptics adapter with graded strength. Android: Vibrator with duration + amplitude (API 26+),
    /// falling back to a plain vibrate; iOS: system vibration. No-op in the Editor / WebGL or when turned off.
    /// </summary>
    public sealed class HapticsService
    {
        private const float MinInterval = 0.06f; // a chain of kills in one frame = one buzz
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
            if (!IsSupported || !_settings.HapticsEnabled) return;
            var now = Time.unscaledTime;
            if (kind != HapticKind.Heavy && kind != HapticKind.Success && now - _lastTime < MinInterval) return;
            _lastTime = now;
#if UNITY_ANDROID && !UNITY_EDITOR
            switch (kind)
            {
                case HapticKind.Light: Android(new long[] { 0, 25 }, new[] { 0, 90 }); break;
                case HapticKind.Medium: Android(new long[] { 0, 45 }, new[] { 0, 180 }); break;
                case HapticKind.Heavy: Android(new long[] { 0, 120, 60, 220 }, new[] { 0, 255, 0, 200 }); break;
                case HapticKind.Success: Android(new long[] { 0, 40, 70, 40 }, new[] { 0, 160, 0, 220 }); break;
            }
#elif UNITY_IOS && !UNITY_EDITOR
            if (kind != HapticKind.Light) Handheld.Vibrate(); // iOS has no strength control without a native plugin
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaObject _vibrator;
        private static int _sdk = -1;

        private static void Android(long[] timings, int[] amplitudes)
        {
            try
            {
                if (_vibrator == null)
                {
                    using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    using var version = new AndroidJavaClass("android.os.Build$VERSION");
                    _sdk = version.GetStatic<int>("SDK_INT");
                }
                if (_vibrator == null) { Handheld.Vibrate(); return; }
                if (_sdk >= 26)
                {
                    using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");
                    using var effect = effectClass.CallStatic<AndroidJavaObject>("createWaveform", timings, amplitudes, -1);
                    _vibrator.Call("vibrate", effect);
                }
                else
                {
                    long total = 0;
                    foreach (var t in timings) total += t;
                    _vibrator.Call("vibrate", total);
                }
            }
            catch (System.Exception) { Handheld.Vibrate(); }
        }
#endif
    }
}
