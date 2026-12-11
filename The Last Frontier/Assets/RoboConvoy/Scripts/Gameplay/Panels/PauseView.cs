using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    public sealed class PauseView : MonoBehaviour
    {
        [SerializeField] private Button resume;
        [SerializeField] private Button restart;
        [SerializeField] private Button settings;
        [SerializeField] private Button home;

        public Button Resume => resume;
        public Button Restart => restart;
        public Button Settings => settings;
        public Button Home => home;

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible) AudioService.Instance?.Play(visible ? "ui_panel_open" : "ui_panel_close", 0.7f, 0f);
            gameObject.SetActive(visible);
        }

        public void SetInteractable(bool value)
        {
            resume.interactable = restart.interactable = home.interactable = value;
            if (settings != null) settings.interactable = value;
        }
    }
}
