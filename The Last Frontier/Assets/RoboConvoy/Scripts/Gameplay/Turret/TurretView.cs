using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// Turret visuals. Gameplay pivot is LevelDefinition.TurretPivot; this only shows aim and recoil.
    /// The base is never rotated (spec §5.3); only the head turns (16 directional frames), plus aim line and crosshair.
    /// </summary>
    public sealed class TurretView : MonoBehaviour
    {
        [SerializeField] private LineRenderer aimLine;
        [SerializeField] private Transform crosshair;
        [SerializeField] private DirectionalSpriteView head;
        [SerializeField] private Transform barrel;
        [SerializeField] private Transform recoilTarget;
        [SerializeField] private float muzzleDistance = 0.6f;
        [SerializeField] private float aimLineLength = 3f;
        [SerializeField] private float recoilDistance = 0.08f;
        [SerializeField] private float recoilRecover = 12f;

        private Vector3 _recoilRest;
        private float _recoil;
        private Vector2 _dir = Vector2.up;

        public float MuzzleDistance => muzzleDistance;

        private void Awake()
        {
            if (recoilTarget != null) _recoilRest = recoilTarget.localPosition;
            SetAiming(false, Vector2.zero, Vector2.up, Vector2.zero);
        }

        public void SetAiming(bool held, Vector2 pivot, Vector2 direction, Vector2 target)
        {
            _dir = direction;
            if (head != null && direction.sqrMagnitude > 1e-6f) head.SetDirectionExact(direction);
            if (barrel != null && direction.sqrMagnitude > 1e-6f)
                barrel.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f);
            if (aimLine != null)
            {
                aimLine.enabled = held;
                if (held)
                {
                    aimLine.SetPosition(0, pivot); // from under the head: never detaches from the 16-step barrel
                    aimLine.SetPosition(1, pivot + direction * (muzzleDistance + aimLineLength));
                }
            }
            if (crosshair != null)
            {
                crosshair.gameObject.SetActive(held);
                if (held) crosshair.position = target;
            }
        }

        public void OnFired() => _recoil = 1f;

        private void Update()
        {
            if (recoilTarget == null || _recoil <= 0f) return;
            _recoil = Mathf.Max(0f, _recoil - Time.deltaTime * recoilRecover);
            recoilTarget.localPosition = _recoilRest - (Vector3)(_dir * (recoilDistance * _recoil));
        }
    }
}
