using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>App-wide startup and lifecycle hooks. Lives in ProjectContext.</summary>
    public sealed class AppBootstrap : MonoBehaviour, IInitializable
    {
        private SettingsService _settings;

        /// <summary>Raised when the app goes to background (or loses focus on device). Never raised for returning.</summary>
        public event Action WentToBackground;

        [Inject]
        public void Construct(SettingsService settings) => _settings = settings;

        public void Initialize()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused) return;
            _settings?.Save();
            WentToBackground?.Invoke();
        }

        private void OnApplicationFocus(bool focused)
        {
            // In the Editor focus flips whenever another window is clicked; only treat it as background on device.
            if (focused || Application.isEditor) return;
            WentToBackground?.Invoke();
        }

        private void OnApplicationQuit() => _settings?.Save();
    }
}
