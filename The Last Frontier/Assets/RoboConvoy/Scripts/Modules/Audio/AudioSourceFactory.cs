using UnityEngine;

namespace RoboConvoy
{
    public class AudioSourceFactory
    {
        private readonly GameObject _host;

        public AudioSourceFactory(GameObject host) => _host = host;

        public AudioSource Create(bool loop)
        {
            var s = _host.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.ignoreListenerPause = true;
            return s;
        }
    }
}
