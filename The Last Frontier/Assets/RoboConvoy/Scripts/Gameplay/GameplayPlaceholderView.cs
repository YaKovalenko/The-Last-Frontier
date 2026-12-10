using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Temporary result text with Retry and Home until ResultPanel/Pause land in stage 6.</summary>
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
