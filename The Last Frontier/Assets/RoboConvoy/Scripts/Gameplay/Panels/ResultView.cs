using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>One panel for both outcomes; the theme swaps badge, colours and copy.</summary>
    public sealed class ResultView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private TMP_Text destroyed;
        [SerializeField] private Image badge;
        [SerializeField] private Button primary;
        [SerializeField] private TMP_Text primaryLabel;
        [SerializeField] private Button home;
        [SerializeField] private Transform popTarget;

        [Header("Themes")]
        [SerializeField] private Sprite victoryBadge;
        [SerializeField] private Sprite defeatBadge;
        [SerializeField] private Color victoryColor = new Color(1f, 0.78f, 0.2f);
        [SerializeField] private Color defeatColor = new Color(0.9f, 0.25f, 0.2f);
        [SerializeField] private float popDuration = 0.25f;

        private float _popAge = float.MaxValue;

        public Button Primary => primary;
        public Button Home => home;

        public void Show(GameResult result)
        {
            var victory = result.Outcome == Outcome.Victory;
            title.text = victory ? "VICTORY!" : "DEFEAT!";
            title.color = victory ? victoryColor : defeatColor;
            subtitle.text = victory ? "Reactor secured" : "Reactor breached";
            destroyed.text = $"Destroyed {result.Destroyed}/{result.Total}";
            badge.sprite = victory ? victoryBadge : defeatBadge;
            primaryLabel.text = victory ? "PLAY AGAIN" : "RETRY";
            primary.interactable = home.interactable = true;
            gameObject.SetActive(true);
            _popAge = 0f;
        }

        public void Hide() => gameObject.SetActive(false);

        public void Lock() => primary.interactable = home.interactable = false;

        private void Update()
        {
            if (popTarget == null || _popAge > popDuration) return;
            _popAge += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(_popAge / popDuration);
            var s = 1f + 0.15f * Mathf.Sin(t * Mathf.PI) - 0.15f * (1f - t);
            popTarget.localScale = Vector3.one * s;
        }
    }
}
