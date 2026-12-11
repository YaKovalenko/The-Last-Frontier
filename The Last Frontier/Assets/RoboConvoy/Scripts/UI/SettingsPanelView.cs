using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Passive view for the Settings panel. Logic lives in SettingsPresenter.</summary>
    public sealed class SettingsPanelView : MonoBehaviour
    {
        [SerializeField] private Toggle music;
        [SerializeField] private Toggle sfx;
        [SerializeField] private Toggle haptics;
        [SerializeField] private Slider masterVolume;
        [SerializeField] private Button back;

        public Toggle Music => music;
        public Toggle Sfx => sfx;
        public Toggle Haptics => haptics;
        public Slider MasterVolume => masterVolume;
        public Button Back => back;

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible) AudioService.Instance?.Play(visible ? "ui_panel_open" : "ui_panel_close", 0.7f, 0f);
            gameObject.SetActive(visible);
        }
    }
}
