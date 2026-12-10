using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Temporary stage-2 HUD: only a Home button to verify scene flow. Replaced by HUD/Pause in later stages.</summary>
    public sealed class GameplayPlaceholderView : MonoBehaviour
    {
        [SerializeField] private Button home;
        public Button Home => home;
    }
}
