using UnityEngine;
using UnityEngine.UI;

namespace RoboConvoy
{
    /// <summary>Click / toggle / panel-open sounds for uGUI. Added by the scene generator.</summary>
    public sealed class UiSound : MonoBehaviour
    {
        [SerializeField] private string click = "ui_click";
        [SerializeField] private string onEnableSound = "";

        private void Awake()
        {
            if (TryGetComponent<Toggle>(out var t))
                t.onValueChanged.AddListener(v => AudioService.Instance?.Play(v ? "ui_toggle_on" : "ui_toggle_off", 0.7f, 0f));
            else if (TryGetComponent<Slider>(out var s))
                s.onValueChanged.AddListener(_ => AudioService.Instance?.Play("ui_slider_tick", 0.4f, 0.05f, 0.08f));
            else if (TryGetComponent<Button>(out var b) && !string.IsNullOrEmpty(click))
                b.onClick.AddListener(() => AudioService.Instance?.Play(click, 0.8f, 0.03f));
        }

        private void OnEnable()
        {
            if (!string.IsNullOrEmpty(onEnableSound)) AudioService.Instance?.Play(onEnableSound, 0.7f, 0f);
        }

        public static void Add(GameObject go, string click = "ui_click", string onEnable = "")
        {
            var u = go.AddComponent<UiSound>();
            u.click = click;
            u.onEnableSound = onEnable;
        }
    }
}
