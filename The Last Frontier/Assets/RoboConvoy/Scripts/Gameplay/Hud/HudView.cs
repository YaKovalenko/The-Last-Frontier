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
        [SerializeField] private Button settings;
        [SerializeField] private GameObject hint;

        public Button Pause => pause;
        public Button Settings => settings;

        public void SetLevel(string text) { if (levelLabel != null) levelLabel.text = text; }

        [SerializeField] private float fillSpeed = 2.5f;
        [SerializeField] private float labelPunch = 0.3f;

        private float _fillTarget;
        private float _punch;
        private int _lastDestroyed = -1;

        public void SetProgress(int destroyed, int total)
        {
            progressLabel.text = $"{destroyed} / {total}";
            _fillTarget = total > 0 ? destroyed / (float)total : 0f;
            if (_lastDestroyed < 0) progressFill.fillAmount = _fillTarget;      // first set: no animation
            else if (destroyed != _lastDestroyed) _punch = 1f;                 // a kill: label pops
            _lastDestroyed = destroyed;
        }

        private void Update()
        {
            var dt = Time.unscaledDeltaTime;
            progressFill.fillAmount = Mathf.MoveTowards(progressFill.fillAmount, _fillTarget, fillSpeed * dt);
            if (_punch <= 0f) return;
            _punch = Mathf.Max(0f, _punch - dt * 4f);
            progressLabel.transform.localScale = Vector3.one * (1f + Mathf.Sin(_punch * Mathf.PI) * labelPunch);
        }

        public void SetHintVisible(bool visible) { if (hint != null) hint.SetActive(visible); }
    }
}
