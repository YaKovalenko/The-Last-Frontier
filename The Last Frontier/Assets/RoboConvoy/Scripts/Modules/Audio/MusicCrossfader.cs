using UnityEngine;

namespace RoboConvoy
{
    public class MusicCrossfader
    {
        private AudioSource _current, _previous;
        private float _volume = 0.55f, _fade = 1f, _fadeSpeed = 1f;

        public MusicCrossfader(AudioSourceFactory factory)
        {
            _current = factory.Create(true);
            _previous = factory.Create(true);
        }

        public bool IsPlaying(AudioClip clip) => _current.clip == clip && _current.isPlaying;

        public void Play(AudioClip clip, float volume, float fadeTime)
        {
            Swap(fadeTime);
            _current.clip = clip;
            _current.volume = 0f;
            _current.Play();
            _volume = volume;
        }

        public void Stop(float fadeTime)
        {
            Swap(fadeTime);
            _current.Stop();
            _current.clip = null;
        }

        public void Tick(float dt, bool enabled)
        {
            _fade = Mathf.Min(1f, _fade + dt * _fadeSpeed);
            var music = enabled ? _volume : 0f;
            _current.volume = music * _fade;
            _previous.volume = Mathf.Min(_previous.volume, music * (1f - _fade));
            if (_fade >= 1f && _previous.isPlaying) _previous.Stop();
        }

        private void Swap(float fadeTime)
        {
            (_current, _previous) = (_previous, _current);
            _fade = 0f;
            _fadeSpeed = 1f / Mathf.Max(0.05f, fadeTime);
        }
    }
}
