using UnityEngine;

namespace RoboConvoy
{
    public class MusicCue : MonoBehaviour
    {
        [SerializeField] private string track = "music_menu";
        [SerializeField] private float volume = 0.45f;
        private void Start() { AudioService.Instance?.StopAllLoops(); AudioService.Instance?.PlayMusic(track, volume); }
    }
}
