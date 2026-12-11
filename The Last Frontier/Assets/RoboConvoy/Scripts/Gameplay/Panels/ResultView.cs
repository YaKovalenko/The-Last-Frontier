using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>
    /// Victory and Defeat are separate full-screen layouts (as in the approved references).
    /// Every "replay" button reloads the level, every "home" button returns to the menu.
    /// </summary>
    public sealed class ResultView : MonoBehaviour
    {
        [SerializeField] private GameObject victoryRoot;
        [SerializeField] private GameObject defeatRoot;
        [SerializeField] private TMP_Text victoryInfo;
        [SerializeField] private TMP_Text defeatInfo;
        [SerializeField] private TMP_Text victoryTime;
        [SerializeField] private Transform victoryPop;
        [SerializeField] private Transform defeatPop;
        [SerializeField] private Button[] replayButtons = new Button[0];
        [SerializeField] private Button[] homeButtons = new Button[0];
        [SerializeField] private Button settings;
        [SerializeField] private Button next;
        [SerializeField] private float popDuration = 0.25f;

        private Transform _popTarget;
        private float _popAge = float.MaxValue;

        public Button[] ReplayButtons => replayButtons;
        public Button Next => next;
        public Button[] HomeButtons => homeButtons;
        public Button Settings => settings;

        public void Show(GameResult result)
        {
            var victory = result.Outcome == Outcome.Victory;
            victoryRoot.SetActive(victory);
            defeatRoot.SetActive(!victory);
            var info = $"Destroyed {result.Destroyed}/{result.Total}";
            if (victoryInfo != null) victoryInfo.text = info;
            if (defeatInfo != null) defeatInfo.text = info;
            if (victoryTime != null) victoryTime.text = FormatTime(result.ElapsedSeconds);
            SetInteractable(true);
            gameObject.SetActive(true);
            _popTarget = victory ? victoryPop : defeatPop;
            _popAge = 0f;
        }

        public static string FormatTime(float seconds)
        {
            var s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"Time {s / 60}:{s % 60:00}";
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        public void Hide() => gameObject.SetActive(false);

        public void Lock() => SetInteractable(false);

        private void SetInteractable(bool value)
        {
            foreach (var b in replayButtons) b.interactable = value;
            foreach (var b in homeButtons) b.interactable = value;
            if (settings != null) settings.interactable = value;
            if (next != null) next.interactable = value;
        }

        private void Update()
        {
            if (_popTarget == null || _popAge > popDuration) return;
            _popAge += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(_popAge / popDuration);
            var s = 1f + 0.15f * Mathf.Sin(t * Mathf.PI) - 0.15f * (1f - t);
            _popTarget.localScale = Vector3.one * s;
        }
    }
}
