using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text progressLabel;
        [SerializeField] private Image progressFill;
        [SerializeField] private Button pause;
        [SerializeField] private GameObject hint;

        public Button Pause => pause;

        public void SetLevel(string text) => levelLabel.text = text;

        public void SetProgress(int destroyed, int total)
        {
            progressLabel.text = $"{destroyed} / {total}";
            progressFill.fillAmount = total > 0 ? destroyed / (float)total : 0f;
        }

        public void SetHintVisible(bool visible) => hint.SetActive(visible);
    }
}
