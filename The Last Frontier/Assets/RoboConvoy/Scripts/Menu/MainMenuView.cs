using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button play;
        [SerializeField] private Button settings;
        [SerializeField] private GameObject root;

        [Header("Level selector")]
        [SerializeField] private Button prevLevel;
        [SerializeField] private Button nextLevel;
        [SerializeField] private TMP_Text levelLabel;

        public Button Play => play;
        public Button Settings => settings;
        public Button PrevLevel => prevLevel;
        public Button NextLevel => nextLevel;

        public void SetVisible(bool visible) => root.SetActive(visible);

        public void SetLevel(int number, int count, string title)
        {
            if (levelLabel != null) levelLabel.text = $"LEVEL {number}\n<size=62%><color=#FFD23F>{title.ToUpperInvariant()}</color></size>";
            var many = count > 1;
            if (prevLevel != null) prevLevel.gameObject.SetActive(many);
            if (nextLevel != null) nextLevel.gameObject.SetActive(many);
        }
    }
}
