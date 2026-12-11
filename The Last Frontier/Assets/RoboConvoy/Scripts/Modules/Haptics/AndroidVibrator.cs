using UnityEngine;

namespace RoboConvoy
{
    public static class AndroidVibrator
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private const int WaveformApi = 26;
        private static AndroidJavaObject _vibrator;
        private static int _sdk = -1;

        public static void Vibrate(long[] timings, int[] amplitudes)
        {
            try
            {
                if (_vibrator == null) Connect();
                if (_vibrator == null) Handheld.Vibrate();
                else if (_sdk >= WaveformApi) Waveform(timings, amplitudes);
                else _vibrator.Call("vibrate", Total(timings));
            }
            catch (System.Exception) { Handheld.Vibrate(); }
        }

        private static void Connect()
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            using var version = new AndroidJavaClass("android.os.Build$VERSION");
            _sdk = version.GetStatic<int>("SDK_INT");
        }

        private static void Waveform(long[] timings, int[] amplitudes)
        {
            using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");
            using var effect = effectClass.CallStatic<AndroidJavaObject>("createWaveform", timings, amplitudes, -1);
            _vibrator.Call("vibrate", effect);
        }

        private static long Total(long[] timings)
        {
            long total = 0;
            foreach (var t in timings) total += t;
            return total;
        }
#else
        public static void Vibrate(long[] timings, int[] amplitudes) { }
#endif
    }
}
