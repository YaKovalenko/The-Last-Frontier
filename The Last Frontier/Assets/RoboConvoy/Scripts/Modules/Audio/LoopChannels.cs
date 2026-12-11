using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    public class LoopChannels
    {
        private const float FadeSpeed = 2f;

        private readonly AudioSourceFactory _factory;
        private readonly Dictionary<string, AudioSource> _sources = new Dictionary<string, AudioSource>();
        private readonly Dictionary<string, float> _targets = new Dictionary<string, float>();

        public LoopChannels(AudioSourceFactory factory) => _factory = factory;

        public bool Has(string id) => _sources.ContainsKey(id);

        public void Add(string id, AudioClip clip)
        {
            var src = _factory.Create(true);
            src.clip = clip;
            src.volume = 0f;
            _sources[id] = src;
        }

        public void Set(string id, bool on, float volume)
        {
            _targets[id] = on ? volume : 0f;
            var src = _sources[id];
            if (on && !src.isPlaying) src.Play();
        }

        public void StopAll()
        {
            foreach (var id in new List<string>(_targets.Keys)) _targets[id] = 0f;
        }

        public void Tick(float dt, float sfxGain)
        {
            foreach (var kv in _sources)
            {
                var target = _targets.TryGetValue(kv.Key, out var t) ? t * sfxGain : 0f;
                Fade(kv.Value, target, dt);
            }
        }

        private static void Fade(AudioSource src, float target, float dt)
        {
            src.volume = Mathf.MoveTowards(src.volume, target, dt * FadeSpeed);
            if (src.volume <= 0f && target <= 0f && src.isPlaying) src.Stop();
            else if (target > 0f && !src.isPlaying) src.Play();
        }
    }
}
