using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class DangerWarning : IInitializable, ITickable
    {
        private const float MaxAlpha = 0.85f;
        private const float AlarmFrom = 0.35f;

        private readonly FeelSettings _settings;
        private readonly ConvoyController _convoy;
        private readonly ConvoyMotion _motion;
        private readonly GameSession _session;

        public DangerWarning(FeelSettings settings, ConvoyController convoy, ConvoyMotion motion, GameSession session)
        {
            _settings = settings;
            _convoy = convoy;
            _motion = motion;
            _session = session;
        }

        public void Initialize()
        {
            if (_settings.DangerVignette != null) _settings.DangerVignette.color = new Color(1f, 0f, 0f, 0f);
        }

        public void Tick()
        {
            var vignette = _settings.DangerVignette;
            if (vignette == null) return;
            var danger = Danger();
            var pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * (4f + danger * 6f));
            vignette.color = new Color(1f, 1f, 1f, danger * MaxAlpha * pulse);
            AudioService.Instance?.Loop("sfx_danger_alarm", danger > AlarmFrom, 0.3f);
        }

        private float Danger()
        {
            if (_session.State != GameState.Playing || _motion.PathLength <= 0f) return 0f;
            return Mathf.InverseLerp(_settings.DangerFrom, 1f, LeadDistance() / _motion.PathLength);
        }

        private float LeadDistance()
        {
            var lead = 0f;
            var views = _convoy.Views;
            for (var i = 0; i < views.Count; i++)
                if (views[i].IsAlive) lead = Mathf.Max(lead, _motion.DistanceOf(i));
            return lead;
        }
    }
}
