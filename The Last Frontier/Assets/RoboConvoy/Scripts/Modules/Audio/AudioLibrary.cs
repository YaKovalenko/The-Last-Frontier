using System.Collections.Generic;
using UnityEngine;

namespace RoboConvoy
{
    [CreateAssetMenu(menuName = "RoboConvoy/Audio Library", fileName = "AudioLibrary")]
    public class AudioLibrary : ScriptableObject
    {
        [SerializeField] private AudioClip[] clips = new AudioClip[0];

        private Dictionary<string, List<AudioClip>> _map;

        public AudioClip Get(string id)
        {
            if (_map == null) Build();
            if (!_map.TryGetValue(id, out var list) || list.Count == 0) return null;
            return list[list.Count == 1 ? 0 : Random.Range(0, list.Count)];
        }

        private void Build()
        {
            _map = new Dictionary<string, List<AudioClip>>();
            foreach (var c in clips)
            {
                if (c == null) continue;
                Add(c.name, c);
                var u = c.name.LastIndexOf('_');
                if (u > 0 && int.TryParse(c.name.Substring(u + 1), out _)) Add(c.name.Substring(0, u), c);
            }
        }

        private void Add(string key, AudioClip c)
        {
            if (!_map.TryGetValue(key, out var list)) _map[key] = list = new List<AudioClip>();
            list.Add(c);
        }
    }
}
