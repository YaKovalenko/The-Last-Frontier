using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy.Editor
{
    internal class GameplayUi
    {
        public Image Vignette;
        public HudView Hud;
        public UpgradeCardView[] Cards;
        public RectTransform Banner;
        public TextMeshProUGUI BannerText;
        public PauseView Pause;
        public ResultView Result;
        public SettingsPanelView Settings;
    }
}
