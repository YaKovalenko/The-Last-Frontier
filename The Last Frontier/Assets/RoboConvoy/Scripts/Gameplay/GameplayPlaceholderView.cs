using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Temporary HUD for stages 2–4: progress/result text, Retry and Home. Replaced by real HUD/Pause/Result later.</summary>
    public sealed class GameplayPlaceholderView : MonoBehaviour
    {
        [SerializeField] private TMP_Text status;
        [SerializeField] private Button retry;
        [SerializeField] private Button home;

        public TMP_Text Status => status;
        public Button Retry => retry;
        public Button Home => home;
    }
}
