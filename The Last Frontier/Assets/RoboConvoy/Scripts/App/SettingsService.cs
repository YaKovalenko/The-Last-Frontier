using System;
using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Single source of truth for user settings. Applies immediately, persists on Save().</summary>
    public sealed class SettingsService
    {
        public const bool DefaultMusic = true;
        public const bool DefaultSfx = true;
        public const bool DefaultHaptics = true;
        public const float DefaultMasterVolume = 0.8f;

        private readonly SettingsStorage _storage;
        private bool _dirty;

        public bool MusicEnabled { get; private set; }
        public bool SfxEnabled { get; private set; }
        public bool HapticsEnabled { get; private set; }
        public float MasterVolume { get; private set; }

        public event Action SettingsChanged;

        public SettingsService(SettingsStorage storage)
        {
            _storage = storage;
            MusicEnabled = storage.LoadBool(nameof(MusicEnabled), DefaultMusic);
            SfxEnabled = storage.LoadBool(nameof(SfxEnabled), DefaultSfx);
            HapticsEnabled = storage.LoadBool(nameof(HapticsEnabled), DefaultHaptics);
            MasterVolume = storage.LoadFloat01(nameof(MasterVolume), DefaultMasterVolume);
        }

        public void SetMusic(bool value) { if (MusicEnabled == value) return; MusicEnabled = value; Changed(); }
        public void SetSfx(bool value) { if (SfxEnabled == value) return; SfxEnabled = value; Changed(); }
        public void SetHaptics(bool value) { if (HapticsEnabled == value) return; HapticsEnabled = value; Changed(); }

        public void SetMasterVolume(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(MasterVolume, value)) return;
            MasterVolume = value;
            Changed();
        }

        public void Save()
        {
            if (!_dirty) return;
            _storage.SaveBool(nameof(MusicEnabled), MusicEnabled);
            _storage.SaveBool(nameof(SfxEnabled), SfxEnabled);
            _storage.SaveBool(nameof(HapticsEnabled), HapticsEnabled);
            _storage.SaveFloat(nameof(MasterVolume), MasterVolume);
            _storage.Flush();
            _dirty = false;
        }

        private void Changed()
        {
            _dirty = true;
            SettingsChanged?.Invoke();
        }
    }
}
