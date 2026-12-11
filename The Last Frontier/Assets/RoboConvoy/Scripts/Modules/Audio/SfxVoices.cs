using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class SfxVoices
    {
        private readonly AudioSource[] _voices;
        private readonly Dictionary<string, float> _lastPlayed = new Dictionary<string, float>();
        private int _next;

        public SfxVoices(AudioSourceFactory factory, int count)
        {
            _voices = new AudioSource[count];
            for (var i = 0; i < count; i++) _voices[i] = factory.Create(false);
        }

        public bool IsThrottled(string id, float minInterval) =>
            _lastPlayed.TryGetValue(id, out var last) && Time.unscaledTime - last < minInterval;

        public void Play(string id, AudioClip clip, float volume, float pitchJitter)
        {
            _lastPlayed[id] = Time.unscaledTime;
            var src = _voices[_next];
            _next = (_next + 1) % _voices.Length;
            src.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            src.PlayOneShot(clip, volume);
        }
    }
}
