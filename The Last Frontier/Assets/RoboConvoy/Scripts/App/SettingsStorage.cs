using UnityEngine;

namespace RoboConvoy
{
    /// <summary>PlayerPrefs-backed persistence for settings. Values are validated on read.</summary>
    public sealed class SettingsStorage
    {
        private const string Prefix = "RoboConvoy.Settings.v1.";

        public bool LoadBool(string key, bool fallback)
        {
            var full = Prefix + key;
            if (!PlayerPrefs.HasKey(full)) return fallback;
            var v = PlayerPrefs.GetInt(full, fallback ? 1 : 0);
            return v == 0 || v == 1 ? v == 1 : fallback;
        }

        public float LoadFloat01(string key, float fallback)
        {
            var full = Prefix + key;
            if (!PlayerPrefs.HasKey(full)) return fallback;
            var v = PlayerPrefs.GetFloat(full, fallback);
            return float.IsNaN(v) || v < 0f || v > 1f ? fallback : v;
        }

        public void SaveBool(string key, bool value) => PlayerPrefs.SetInt(Prefix + key, value ? 1 : 0);
        public void SaveFloat(string key, float value) => PlayerPrefs.SetFloat(Prefix + key, value);
        public void Flush() => PlayerPrefs.Save();
    }
}
