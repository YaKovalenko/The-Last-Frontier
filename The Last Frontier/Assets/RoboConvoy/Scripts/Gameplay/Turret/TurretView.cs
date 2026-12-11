using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// Turret visuals. Gameplay pivot is LevelDefinition.TurretPivot; the base never rotates (spec §5.3).
    /// The head has 16 drawn frames whose barrels are not at exact 22.5° steps and whose bodies are not centred
    /// in the image, so each frame carries measured data (body centre and barrel tip, in sprite pixels).
    /// Per aim direction: pick the frame whose real barrel angle is closest, rotate it by the small remainder
    /// around its body centre, and put the body centre on the pivot. The barrel tip then lies exactly on the
    /// aim ray, so the laser and shots start at the drawn muzzle in every frame and during turning.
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

        private LineRenderer _glow;
        private static Material _glowMaterial;

        private float _recoil;
        private Vector2 _dir = Vector2.up;
        private Vector3 _headBase;
        private Vector2 _muzzle;
        private bool _hasMuzzle;

        public float MuzzleDistance => muzzleDistance;

        /// <summary>World position of the drawn barrel tip for the current aim (falls back to pivot + dir * distance).</summary>
        public Vector2 MuzzlePosition(Vector2 pivot) => _hasMuzzle ? _muzzle : pivot + _dir * muzzleDistance;

        private bool HasFrameData => head != null && headCenters.Length == 16 && headTips.Length == 16;

        private void Awake()
        {
            SetupBeam();
            SetAiming(false, transform.position, Vector2.up, Vector2.zero);
        }

        /// <summary>
        /// Aim beam = thin bright core (aimLine) + wide soft glow built here, both running from the muzzle to the
        /// aim point and fading out towards it. Built at runtime so existing level prefabs need no changes.
        /// </summary>
        private void SetupBeam()
        {
            if (aimLine == null) return;
            aimLine.widthMultiplier = beamCoreWidth;
            aimLine.numCapVertices = 4;
            aimLine.colorGradient = Fade(beamCore);

            var go = new GameObject("AimGlow");
            go.transform.SetParent(aimLine.transform, false);
            _glow = go.AddComponent<LineRenderer>();
            _glow.useWorldSpace = true;
            _glow.positionCount = 2;
            _glow.numCapVertices = 6;
            _glow.widthMultiplier = beamGlowWidth;
            _glow.textureMode = LineTextureMode.Stretch;
            _glow.sharedMaterial = GlowMaterial(aimLine.sharedMaterial);
            _glow.colorGradient = Fade(beamGlow);
            _glow.sortingLayerID = aimLine.sortingLayerID;
            _glow.sortingOrder = aimLine.sortingOrder - 1;
            _glow.enabled = false;
        }

        private static Gradient Fade(Color c)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(c, 0f), new GradientColorKey(c, 1f) },
                new[] { new GradientAlphaKey(c.a, 0f), new GradientAlphaKey(c.a * 0.8f, 0.55f), new GradientAlphaKey(0f, 1f) });
            return g;
        }

        /// <summary>Soft gaussian across the beam width (V axis of the line).</summary>
        private static Material GlowMaterial(Material template)
        {
            if (_glowMaterial != null) return _glowMaterial;
            const int h = 64;
            var tex = new Texture2D(1, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (var y = 0; y < h; y++)
            {
                var d = (y - (h - 1) * 0.5f) / (h * 0.5f);
                tex.SetPixel(0, y, new Color(1f, 1f, 1f, Mathf.Exp(-d * d * 2.2f)));
            }
            tex.Apply();
            _glowMaterial = new Material(template) { mainTexture = tex };
            return _glowMaterial;
        }

        public void SetAiming(bool held, Vector2 pivot, Vector2 direction, Vector2 target)
        {
            if (direction.sqrMagnitude > 1e-6f) _dir = direction.normalized;
            PoseHead(pivot);

            var muzzle = MuzzlePosition(pivot);
            if (aimLine != null)
            {
                aimLine.enabled = held;
                if (_glow != null) _glow.enabled = held;
                if (held)
                {
                    // to the finger (along the aim ray), at least aimLineLength, at most beamMaxLength
                    var reach = beamMaxLength; // full beam to the screen edge, not cut at the finger
                    var end = muzzle + _dir * reach;
                    aimLine.SetPosition(0, muzzle);
                    aimLine.SetPosition(1, end);
                    if (_glow != null)
                    {
                        _glow.SetPosition(0, muzzle);
                        _glow.SetPosition(1, end);
                        _glow.widthMultiplier = beamGlowWidth * (0.9f + 0.2f * Mathf.PerlinNoise(Time.time * 12f, 0f));
                    }
                }
            }
            if (crosshair != null)
            {
                crosshair.gameObject.SetActive(false); // reticle removed: the beam alone shows the aim
                if (held) crosshair.position = target;
            }
        }

        private void PoseHead(Vector2 pivot)
        {
            if (barrel != null)
                barrel.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg - 90f);
            if (!HasFrameData)
            {
                if (head != null) head.SetDirectionExact(_dir);
                _hasMuzzle = false;
                return;
            }

            var aim = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
            int best = 0;
            var bestDelta = float.MaxValue;
            for (var i = 0; i < 16; i++)
            {
                var v = headTips[i] - headCenters[i];
                var delta = Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg, aim));
                if (delta < bestDelta) { bestDelta = delta; best = i; }
            }
            head.SetFrame(best);

            var t = head.transform;
            var scale = t.localScale.x / headPixelsPerUnit;     // sprite pixels -> parent (pivot) units
            var barrelVec = headTips[best] - headCenters[best];
            var residual = Mathf.DeltaAngle(Mathf.Atan2(barrelVec.y, barrelVec.x) * Mathf.Rad2Deg, aim);
            var rot = Quaternion.Euler(0f, 0f, residual);
            t.localRotation = rot;
            _headBase = -(rot * (Vector3)(headCenters[best] * scale)); // body centre sits on the pivot
            t.localPosition = _headBase - (Vector3)(_dir * (recoilDistance * _recoil));

            var parent = t.parent;
            var tipLocal = (Vector2)(rot * (Vector3)(barrelVec * scale)); // from body centre (= pivot)
            _muzzle = parent != null ? (Vector2)parent.TransformPoint(tipLocal) : pivot + tipLocal;
            _hasMuzzle = true;
        }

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
