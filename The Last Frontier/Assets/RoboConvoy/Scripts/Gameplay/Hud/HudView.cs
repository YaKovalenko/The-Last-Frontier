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
        [SerializeField] private TMP_Text waveLabel;
        [SerializeField] private Image[] waveDots = new Image[0];
        [SerializeField] private Sprite dotDone;
        [SerializeField] private Sprite dotEmpty;
        [SerializeField] private GameObject waveSkull;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private Image reactorFill;
        [SerializeField] private TMP_Text reactorLabel;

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
            if (progressLabel == null || progressFill == null) return;
            progressLabel.text = $"{destroyed} / {total}";
            _fillTarget = total > 0 ? destroyed / (float)total : 0f;
            if (_lastDestroyed < 0) progressFill.fillAmount = _fillTarget;      // first set: no animation
            else if (destroyed != _lastDestroyed) _punch = 1f;                 // a kill: label pops
            _lastDestroyed = destroyed;
        }

        private void Update()
        {
            var dt = Time.unscaledDeltaTime;
            if (progressFill != null) progressFill.fillAmount = Mathf.MoveTowards(progressFill.fillAmount, _fillTarget, fillSpeed * dt);
            if (_punch <= 0f) return;
            _punch = Mathf.Max(0f, _punch - dt * 4f);
            progressLabel.transform.localScale = Vector3.one * (1f + Mathf.Sin(_punch * Mathf.PI) * labelPunch);
        }

        /// <summary>"WAVE n/N" plus one dot per wave before the last (done = yellow) and a skull for the final wave.</summary>
        public void SetWave(int index, int count)
        {
            if (waveLabel != null) waveLabel.text = $"WAVE {index + 1}/{count}";
            for (var i = 0; i < waveDots.Length; i++)
            {
                var on = i < count - 1;
                waveDots[i].gameObject.SetActive(on);
                if (on) waveDots[i].sprite = i < index ? dotDone : dotEmpty;
            }
            if (waveSkull != null) waveSkull.transform.localScale = Vector3.one * (index == count - 1 ? 1.15f : 1f);
        }

        private float _coinPunch, _reactorTarget = 1f, _reactorShake;

        public void SetCoins(int coins, bool punch)
        {
            if (coinsLabel == null) return;
            coinsLabel.text = coins.ToString();
            if (punch) _coinPunch = 1f;
        }

        public void SetReactor(int hp, int max, bool hit)
        {
            if (reactorLabel != null) reactorLabel.text = $"{hp} / {max}";
            _reactorTarget = max > 0 ? hp / (float)max : 0f;
            if (hit) _reactorShake = 1f;
        }

        private void LateUpdate()
        {
            var dt = Time.unscaledDeltaTime;
            if (reactorFill != null) reactorFill.fillAmount = Mathf.MoveTowards(reactorFill.fillAmount, _reactorTarget, dt * 1.5f);
            if (coinsLabel != null && _coinPunch > 0f)
            {
                _coinPunch = Mathf.Max(0f, _coinPunch - dt * 5f);
                coinsLabel.transform.localScale = Vector3.one * (1f + Mathf.Sin(_coinPunch * Mathf.PI) * 0.3f);
            }
            if (reactorLabel != null && _reactorShake > 0f)
            {
                _reactorShake = Mathf.Max(0f, _reactorShake - dt * 3f);
                var p = reactorLabel.transform.parent;
                if (p != null) p.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 60f) * 3f * _reactorShake);
            }
        }

        public void SetHintVisible(bool visible) { if (hint != null) hint.SetActive(visible); }
    }
}
