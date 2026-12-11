using System;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace RoboConvoy
{
    public class AudioService : IInitializable, IDisposable
    {
        private const int Voices = 12;

        public static AudioService Instance { get; private set; }

        private readonly SettingsService _settings;
        private readonly AudioLibrary _library;
        private readonly AudioMixerBinding _mixer;
        private GameObject _host;
        private SfxVoices _sfx;
        private LoopChannels _loops;
        private MusicCrossfader _music;

        public AudioService(SettingsService settings, [InjectOptional] AudioMixer mixer, [InjectOptional] AudioLibrary library)
        {
            _settings = settings;
            _library = library;
            _mixer = new AudioMixerBinding(settings, mixer);
        }

        public bool CanPlaySfx => _settings.SfxEnabled && _settings.MasterVolume > 0f;
        public bool CanPlayMusic => _settings.MusicEnabled && _settings.MasterVolume > 0f;

        public void Initialize()
        {
            Instance = this;
            var factory = new AudioSourceFactory(CreateHost());
            _sfx = new SfxVoices(factory, Voices);
            _loops = new LoopChannels(factory);
            _music = new MusicCrossfader(factory);
            _settings.SettingsChanged += _mixer.Apply;
            _mixer.Apply();
        }

        public void Dispose()
        {
            _settings.SettingsChanged -= _mixer.Apply;
            if (Instance == this) Instance = null;
            if (_host != null) UnityEngine.Object.Destroy(_host);
        }

        public void Play(string id, float volume = 1f, float pitchJitter = 0.05f, float minInterval = 0.04f)
        {
            if (!CanPlaySfx || _library == null || _sfx == null || _sfx.IsThrottled(id, minInterval)) return;
            var clip = _library.Get(id);
            if (clip != null) _sfx.Play(id, clip, volume, pitchJitter);
        }

        public void Loop(string id, bool on, float volume = 0.5f)
        {
            if (_library == null || _loops == null) return;
            if (!_loops.Has(id) && !TryAddLoop(id, on)) return;
            _loops.Set(id, on, volume);
        }

        public void StopAllLoops() => _loops?.StopAll();

        public void PlayMusic(string id, float volume = 0.55f, float fadeTime = 0.8f)
        {
            if (_library == null || _music == null) return;
            var clip = _library.Get(id);
            if (clip == null || _music.IsPlaying(clip)) return;
            _music.Play(clip, volume, fadeTime);
        }

        public void StopMusic(float fadeTime = 0.6f) => _music?.Stop(fadeTime);

        internal void Tick(float dt)
        {
            if (_music == null) return;
            _music.Tick(dt, CanPlayMusic);
            _loops.Tick(dt, CanPlaySfx ? 1f : 0f);
        }

        private bool TryAddLoop(string id, bool on)
        {
            var clip = on ? _library.Get(id) : null;
            if (clip == null) return false;
            _loops.Add(id, clip);
            return true;
        }

        private GameObject CreateHost()
        {
            _host = new GameObject("Audio");
            UnityEngine.Object.DontDestroyOnLoad(_host);
            _host.AddComponent<AudioRunner>().Service = this;
            return _host;
        }
    }
}
