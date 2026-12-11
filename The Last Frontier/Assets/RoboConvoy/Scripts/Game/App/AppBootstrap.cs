using System;
using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class AppBootstrap : MonoBehaviour, IInitializable
    {
        private SettingsService _settings;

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
            if (focused || Application.isEditor) return;
            WentToBackground?.Invoke();
        }

        private void OnApplicationQuit() => _settings?.Save();
    }
}
