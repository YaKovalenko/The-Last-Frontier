using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class TurretChargeFx : IInitializable, ITickable
    {
        private const float TurnSpeedForSound = 25f;

        private readonly FeelSettings _settings;
        private readonly FxSprites _sprites;
        private readonly TurretInput _input;
        private readonly TurretController _turret;
        private readonly GameSession _session;
        private readonly TurretMuzzle _muzzle;
        private SpriteRenderer _charge;
        private float _lastAim;

        public TurretChargeFx(FeelSettings settings, FxSprites sprites, TurretInput input, TurretController turret,
            GameSession session, TurretMuzzle muzzle)
        {
            _settings = settings;
            _sprites = sprites;
            _input = input;
            _turret = turret;
            _session = session;
            _muzzle = muzzle;
        }

        public void Initialize()
        {
            var frames = _settings.ChargeFrames;
            if (frames.Length > 0) _charge = _sprites.Create("TurretCharge", frames[0], _settings.ChargeWidth, 2100);
        }

        public void Tick()
        {
            if (_charge == null) return;
            var on = _input.IsHeld && _session.State == GameState.Playing;
            _charge.enabled = on;
            AudioService.Instance?.Loop("sfx_charge", on, 0.18f);
            AudioService.Instance?.Loop("sfx_turret_rotate", on && IsTurning(), 0.22f);
            if (on) Animate();
        }

        private bool IsTurning()
        {
            var dt = Time.unscaledDeltaTime;
            var angle = Mathf.Atan2(_turret.AimDirection.y, _turret.AimDirection.x) * Mathf.Rad2Deg;
            var turning = dt > 0f && Mathf.Abs(Mathf.DeltaAngle(_lastAim, angle)) / dt > TurnSpeedForSound;
            _lastAim = angle;
            return turning;
        }

        private void Animate()
        {
            var frames = _settings.ChargeFrames;
            _charge.transform.position = _muzzle.Position;
            _charge.sprite = frames[(int)(Time.time * _settings.FrameRate) % frames.Length];
        }
    }
}
