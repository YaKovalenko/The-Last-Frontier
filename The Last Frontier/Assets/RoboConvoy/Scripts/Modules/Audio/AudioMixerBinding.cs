using UnityEngine;
using UnityEngine.Audio;

namespace RoboConvoy
{
    public class AudioMixerBinding
    {
        private const float MutedDb = -80f;

        private readonly SettingsService _settings;
        private readonly AudioMixer _mixer;

        public AudioMixerBinding(SettingsService settings, AudioMixer mixer)
        {
            _settings = settings;
            _mixer = mixer;
        }

        public void Apply()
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
