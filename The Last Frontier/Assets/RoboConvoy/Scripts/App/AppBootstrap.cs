using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>App-wide startup and lifecycle hooks. Lives in ProjectContext.</summary>
    public sealed class AppBootstrap : MonoBehaviour, IInitializable
    {
        private SettingsService _settings;

        [Inject]
        public void Construct(SettingsService settings) => _settings = settings;

        public void Initialize()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) _settings?.Save();
        }

        private void OnApplicationQuit() => _settings?.Save();
    }
}
