using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace RoboConvoy
{
    /// <summary>
    /// App-lifetime audio: one-shots from a small voice pool (rate-limited per clip), named loops and
    /// cross-faded music. Settings: Sound/Music toggles mute their groups, the slider drives master volume
    /// (AudioMixer when assigned, AudioListener.volume otherwise).
    /// </summary>
    public sealed class AudioService : IInitializable, IDisposable
    {
        private const float MutedDb = -80f;
        private const int Voices = 12;

        public static AudioService Instance { get; private set; }

        private readonly SettingsService _settings;
        private readonly AudioMixer _mixer;
        private readonly AudioLibrary _library;
        private readonly Dictionary<string, float> _lastPlayed = new Dictionary<string, float>();
        private readonly Dictionary<string, AudioSource> _loops = new Dictionary<string, AudioSource>();
        private readonly Dictionary<string, float> _loopTarget = new Dictionary<string, float>();
        private AudioSource[] _voices;
        private AudioSource _musicA, _musicB;
        private float _musicVolume = 0.55f, _fade = 1f, _fadeSpeed = 1f;
        private GameObject _host;
        private int _next;

        public AudioService(SettingsService settings, [InjectOptional] AudioMixer mixer, [InjectOptional] AudioLibrary library)
        {
            _settings = settings;
            _mixer = mixer;
            _library = library;
        }

        public bool CanPlaySfx => _settings.SfxEnabled && _settings.MasterVolume > 0f;
        public bool CanPlayMusic => _settings.MusicEnabled && _settings.MasterVolume > 0f;

        public void Initialize()
        {
            Instance = this;
            _host = new GameObject("Audio");
            UnityEngine.Object.DontDestroyOnLoad(_host);
            _host.AddComponent<AudioRunner>().Service = this;
            _voices = new AudioSource[Voices];
            for (var i = 0; i < Voices; i++) _voices[i] = NewSource(false);
            _musicA = NewSource(true);
            _musicB = NewSource(true);
            _settings.SettingsChanged += Apply;
            Apply();
        }

        public void Dispose()
        {
            _settings.SettingsChanged -= Apply;
            if (Instance == this) Instance = null;
            if (_host != null) UnityEngine.Object.Destroy(_host);
        }

        /// <summary>One-shot. id may name a variation group ("sfx_shot"). minInterval drops spam of the same id.</summary>
        public void Play(string id, float volume = 1f, float pitchJitter = 0.05f, float minInterval = 0.04f)
        {
            if (!CanPlaySfx || _library == null || _voices == null) return;
            var now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(id, out var last) && now - last < minInterval) return;
            var clip = _library.Get(id);
            if (clip == null) return;
            _lastPlayed[id] = now;
            var src = _voices[_next];
            _next = (_next + 1) % _voices.Length;
            src.pitch = 1f + UnityEngine.Random.Range(-pitchJitter, pitchJitter);
            src.PlayOneShot(clip, volume);
        }

        /// <summary>Named looping sound, faded in/out.</summary>
        public void Loop(string id, bool on, float volume = 0.5f)
        {
            if (_library == null || _host == null) return;
            if (!_loops.TryGetValue(id, out var src))
            {
                if (!on) return;
                var clip = _library.Get(id);
                if (clip == null) return;
                src = NewSource(true);
                src.clip = clip;
                src.volume = 0f;
                _loops[id] = src;
            }
            _loopTarget[id] = on ? volume : 0f;
            if (on && !src.isPlaying) src.Play();
        }

        public void StopAllLoops()
        {
            foreach (var id in new List<string>(_loopTarget.Keys)) _loopTarget[id] = 0f;
        }

        public void PlayMusic(string id, float volume = 0.55f, float fadeTime = 0.8f)
        {
            if (_library == null || _musicA == null) return;
            var clip = _library.Get(id);
            if (clip == null || (_musicA.clip == clip && _musicA.isPlaying)) return;
            (_musicA, _musicB) = (_musicB, _musicA); // A = incoming
            _musicA.clip = clip;
            _musicA.volume = 0f;
            _musicA.Play();
            _musicVolume = volume;
            _fade = 0f;
            _fadeSpeed = 1f / Mathf.Max(0.05f, fadeTime);
        }

        public void StopMusic(float fadeTime = 0.6f)
        {
            if (_musicA == null) return;
            (_musicA, _musicB) = (_musicB, _musicA);
            _musicA.Stop();
            _musicA.clip = null;
            _fade = 0f;
            _fadeSpeed = 1f / Mathf.Max(0.05f, fadeTime);
        }

        internal void Tick(float dt)
        {
            if (_musicA == null) return;
            _fade = Mathf.Min(1f, _fade + dt * _fadeSpeed);
            var music = CanPlayMusic ? _musicVolume : 0f;
            _musicA.volume = music * _fade;
            _musicB.volume = Mathf.Min(_musicB.volume, music * (1f - _fade));
            if (_fade >= 1f && _musicB.isPlaying) _musicB.Stop();

            var sfx = CanPlaySfx ? 1f : 0f;
            foreach (var kv in _loops)
            {
                var target = _loopTarget.TryGetValue(kv.Key, out var t) ? t * sfx : 0f;
                kv.Value.volume = Mathf.MoveTowards(kv.Value.volume, target, dt * 2f);
                if (kv.Value.volume <= 0f && target <= 0f && kv.Value.isPlaying) kv.Value.Stop();
                else if (target > 0f && !kv.Value.isPlaying) kv.Value.Play();
            }
        }

        private AudioSource NewSource(bool loop)
        {
            var s = _host.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.ignoreListenerPause = true;
            return s;
        }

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

        private sealed class AudioRunner : MonoBehaviour
        {
            public AudioService Service;
            private void Update() => Service?.Tick(Time.unscaledDeltaTime);
        }
    }
}
