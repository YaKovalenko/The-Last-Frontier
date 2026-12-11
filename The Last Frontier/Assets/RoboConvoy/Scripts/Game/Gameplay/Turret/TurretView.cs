using UnityEngine;

namespace RoboConvoy
{
    public class TurretView : MonoBehaviour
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

        [Header("Head frames (measured from Art/Turret/Head, pixels from image centre, y up)")]
        [SerializeField] private float headPixelsPerUnit = 256f;
        [SerializeField] private Vector2[] headCenters =
        {
            new Vector2(0.3f, 17.1f), new Vector2(-1.5f, 17.4f), new Vector2(-2.4f, 17.4f), new Vector2(-4.6f, 17f),
            new Vector2(12.2f, 16.6f), new Vector2(14.2f, 11.6f), new Vector2(10.5f, 6f), new Vector2(10.1f, 6.6f),
            new Vector2(0.4f, -5.2f), new Vector2(-3.5f, -4.8f), new Vector2(-8.9f, -4.2f), new Vector2(-13.3f, -4.3f),
            new Vector2(-15.1f, 4.5f), new Vector2(-13.7f, 8.7f), new Vector2(-12.4f, 11.8f), new Vector2(-9.6f, 10.5f),
        };
        [SerializeField] private Vector2[] headTips =
        {
            new Vector2(-7.5f, -107.5f), new Vector2(-37.5f, -101.5f), new Vector2(-69.5f, -87.5f), new Vector2(-99.5f, -70.5f),
            new Vector2(-112.5f, -20.5f), new Vector2(-105.5f, 37.5f), new Vector2(-82.5f, 77.5f), new Vector2(-79.5f, 81.5f),
            new Vector2(-6.5f, 111.5f), new Vector2(26.5f, 113.5f), new Vector2(53.5f, 99.5f), new Vector2(67.5f, 87.5f),
            new Vector2(106.5f, 14.5f), new Vector2(105.5f, -24.5f), new Vector2(71.5f, -78.5f), new Vector2(46.5f, -98.5f),
        };

        [Header("Beam")]
        [SerializeField] private Color beamCore = new Color(0.85f, 1f, 1f, 1f);
        [SerializeField] private Color beamGlow = new Color(0.2f, 0.9f, 1f, 0.8f);
        [SerializeField] private float beamCoreWidth = 0.08f;
        [SerializeField] private float beamGlowWidth = 0.7f;
        [SerializeField] private float beamMaxLength = 18f;

        private AimBeam _beam;

        private float _recoil;
        private Vector2 _dir = Vector2.up;
        private Vector3 _headBase;
        private Vector2 _muzzle;
        private bool _hasMuzzle;

        public float MuzzleDistance => muzzleDistance;

        public Vector2 MuzzlePosition(Vector2 pivot) => _hasMuzzle ? _muzzle : pivot + _dir * muzzleDistance;

        private bool HasFrameData => head != null && headCenters.Length == 16 && headTips.Length == 16;

        private void Awake()
        {
            SetupBeam();
            SetAiming(false, transform.position, Vector2.up, Vector2.zero);
        }

        private void SetupBeam()
        {
            if (aimLine == null) return;
            _beam = new AimBeam(aimLine, beamCore, beamGlow, beamCoreWidth, beamGlowWidth);
            if (crosshair != null) crosshair.gameObject.SetActive(false);
        }

        public void SetAiming(bool held, Vector2 pivot, Vector2 direction, Vector2 target)
        {
            if (direction.sqrMagnitude > 1e-6f) _dir = direction.normalized;
            PoseHead(pivot);
            if (_beam == null) return;
            _beam.Show(held);
            var muzzle = MuzzlePosition(pivot);
            if (held) _beam.Draw(muzzle, muzzle + _dir * beamMaxLength);
        }

        private float AimAngle => Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;

        private void PoseHead(Vector2 pivot)
        {
            if (barrel != null) barrel.rotation = Quaternion.Euler(0f, 0f, AimAngle - 90f);
            if (HasFrameData) PoseFramedHead(pivot);
            else PoseFreeHead();
        }

        private void PoseFreeHead()
        {
            if (head != null) head.SetDirectionExact(_dir);
            _hasMuzzle = false;
        }

        private void PoseFramedHead(Vector2 pivot)
        {
            var frame = ClosestFrame(AimAngle);
            head.SetFrame(frame);
            var t = head.transform;
            var scale = t.localScale.x / headPixelsPerUnit;
            var barrelVec = headTips[frame] - headCenters[frame];
            var rot = Quaternion.Euler(0f, 0f, Mathf.DeltaAngle(Angle(barrelVec), AimAngle));
            t.localRotation = rot;
            _headBase = -(rot * (Vector3)(headCenters[frame] * scale));
            t.localPosition = _headBase - (Vector3)(_dir * (recoilDistance * _recoil));
            PlaceMuzzle(t.parent, (Vector2)(rot * (Vector3)(barrelVec * scale)), pivot);
        }

        private void PlaceMuzzle(Transform parent, Vector2 tipLocal, Vector2 pivot)
        {
            _muzzle = parent != null ? (Vector2)parent.TransformPoint(tipLocal) : pivot + tipLocal;
            _hasMuzzle = true;
        }

        private int ClosestFrame(float aim)
        {
            var best = 0;
            var bestDelta = float.MaxValue;
            for (var i = 0; i < headTips.Length; i++)
            {
                var delta = Mathf.Abs(Mathf.DeltaAngle(Angle(headTips[i] - headCenters[i]), aim));
                if (delta < bestDelta) { bestDelta = delta; best = i; }
            }
            return best;
        }

        private static float Angle(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;

        public void OnFired() => _recoil = 1f;

        private void Update()
        {
            if (_recoil <= 0f) return;
            _recoil = Mathf.Max(0f, _recoil - Time.deltaTime * recoilRecover);
            var target = HasFrameData ? head.transform : recoilTarget;
            if (target != null)
                target.localPosition = (HasFrameData ? _headBase : Vector3.zero) - (Vector3)(_dir * (recoilDistance * _recoil));
        }
    }
}
