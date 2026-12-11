using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>One upgrade card: icon, level, price. Dimmed when it cannot be bought; "MAX" when done.</summary>
    public sealed class UpgradeCardView : MonoBehaviour
    {
        [SerializeField] private UpgradeKind kind;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text costLabel;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private GameObject highlight;
        [SerializeField] private Image frame;
        [SerializeField] private Sprite frameNormal;
        [SerializeField] private Sprite frameDisabled;

        public UpgradeKind Kind => kind;
        public Button Button => button;

        public void Set(int level, int cost, bool canBuy, bool maxed, bool repeatable)
        {
            if (levelLabel != null) levelLabel.text = repeatable ? "" : level > 0 ? $"Lv.{level}" : "";
            if (costLabel != null) costLabel.text = maxed ? (repeatable ? "FULL" : "MAX") : cost.ToString();
            if (frame != null && frameDisabled != null) frame.sprite = canBuy || maxed ? frameNormal : frameDisabled;
            if (group != null) group.alpha = canBuy || maxed ? 1f : 0.8f;
            button.interactable = canBuy;
            if (highlight != null) highlight.SetActive(canBuy);
        }
    }
}
