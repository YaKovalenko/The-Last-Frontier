using UnityEngine;

namespace RoboConvoy
{
    public class AudioRunner : MonoBehaviour
    {
        public AudioService Service { get; set; }

        private void Update() => Service?.Tick(Time.unscaledDeltaTime);
    }
}
