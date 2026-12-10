using System;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Binds SettingsPanelView to SettingsService. Remembers who opened it (menu or pause).</summary>
    public sealed class SettingsPresenter : IInitializable, IDisposable
    {
        private readonly SettingsPanelView _view;
        private readonly SettingsService _settings;
        private readonly HapticsService _haptics;
        private Action _onBack;

        public SettingsPresenter(SettingsPanelView view, SettingsService settings, HapticsService haptics)
        {
            _view = view;
            _settings = settings;
            _haptics = haptics;
        }

        public bool IsOpen { get; private set; }

        public void Initialize()
        {
            _view.Music.onValueChanged.AddListener(_settings.SetMusic);
            _view.Sfx.onValueChanged.AddListener(_settings.SetSfx);
            _view.Haptics.onValueChanged.AddListener(_settings.SetHaptics);
            _view.MasterVolume.onValueChanged.AddListener(_settings.SetMasterVolume);
            _view.Back.onClick.AddListener(Close);
            _view.Haptics.interactable = _haptics.IsSupported;
            _view.SetVisible(false);
        }

        public void Dispose()
        {
            if (_view == null) return;
            _view.Music.onValueChanged.RemoveListener(_settings.SetMusic);
            _view.Sfx.onValueChanged.RemoveListener(_settings.SetSfx);
            _view.Haptics.onValueChanged.RemoveListener(_settings.SetHaptics);
            _view.MasterVolume.onValueChanged.RemoveListener(_settings.SetMasterVolume);
            _view.Back.onClick.RemoveListener(Close);
        }

        /// <param name="onBack">Called after the panel closes; returns control to the origin screen.</param>
        public void Open(Action onBack)
        {
            _onBack = onBack;
            _view.Music.SetIsOnWithoutNotify(_settings.MusicEnabled);
            _view.Sfx.SetIsOnWithoutNotify(_settings.SfxEnabled);
            _view.Haptics.SetIsOnWithoutNotify(_settings.HapticsEnabled && _haptics.IsSupported);
            _view.MasterVolume.SetValueWithoutNotify(_settings.MasterVolume);
            _view.SetVisible(true);
            IsOpen = true;
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            _view.SetVisible(false);
            _settings.Save();
            var back = _onBack;
            _onBack = null;
            back?.Invoke();
        }
    }
}
