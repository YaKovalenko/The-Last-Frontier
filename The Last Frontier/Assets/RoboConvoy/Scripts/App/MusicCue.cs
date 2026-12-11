using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Starts a music track when the scene starts (menu).</summary>
    public sealed class MusicCue : MonoBehaviour
    {
        [SerializeField] private string track = "music_menu";
        [SerializeField] private float volume = 0.45f;
        private void Start() { AudioService.Instance?.StopAllLoops(); AudioService.Instance?.PlayMusic(track, volume); }
    }
}
