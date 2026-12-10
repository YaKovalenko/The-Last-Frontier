using System;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// Applies settings to the AudioMixer (exposed params: MasterVolume, MusicVolume, SfxVolume).
    /// Without a mixer it falls back to AudioListener.volume so the slider still works.
    /// </summary>
    public sealed class AudioService : IInitializable, IDisposable
    {
        private const float MutedDb = -80f;

        private readonly SettingsService _settings;
        private readonly AudioMixer _mixer;

        public AudioService(SettingsService settings, [InjectOptional] AudioMixer mixer)
        {
            _settings = settings;
            _mixer = mixer;
        }

        public bool CanPlaySfx => _settings.SfxEnabled && _settings.MasterVolume > 0f;
        public bool CanPlayMusic => _settings.MusicEnabled && _settings.MasterVolume > 0f;

        public void Initialize()
        {
            _settings.SettingsChanged += Apply;
            Apply();
        }

        public void Dispose() => _settings.SettingsChanged -= Apply;

        private void Apply()
        {
            if (_mixer == null)
            {
                AudioListener.volume = _settings.MasterVolume;
                return;
            }

            _mixer.SetFloat("MasterVolume", ToDb(_settings.MasterVolume));
            _mixer.SetFloat("MusicVolume", _settings.MusicEnabled ? 0f : MutedDb);
            _mixer.SetFloat("SfxVolume", _settings.SfxEnabled ? 0f : MutedDb);
        }

        private static float ToDb(float linear) =>
            linear <= 0.0001f ? MutedDb : Mathf.Max(MutedDb, 20f * Mathf.Log10(linear));
    }
}
