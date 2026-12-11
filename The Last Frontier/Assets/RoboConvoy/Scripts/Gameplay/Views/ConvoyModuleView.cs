using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Visual + hitbox of one module. Damage is forwarded to DamageResolver (single hit pipeline).</summary>
    public sealed class ConvoyModuleView : MonoBehaviour, IDamageable
    {
        [SerializeField] private DirectionalSpriteView body;
        [SerializeField] private SpriteRenderer shadow;
        [SerializeField] private Collider2D hitbox;
        [SerializeField] private Transform weakMarker;
        [SerializeField] private float flashDuration = 0.08f;
        [SerializeField] private Color flashColor = new Color(1f, 0.45f, 0.45f);
        [SerializeField] private float markerPulseSpeed = 6f;
        [SerializeField] private float markerPulseAmount = 0.15f;
        [Header("Health bar")]
        [SerializeField] private GameObject hpRoot;
        [SerializeField] private Transform hpFill;

        [Header("Motion")]
        [SerializeField] private float bobHeight = 0.04f;
        [SerializeField] private float bobSpeed = 14f;
        [SerializeField] private float hitPunch = 0.14f;
        [SerializeField] private float hitPunchDuration = 0.18f;

        private ConvoyModule _module;
        private DamageResolver _resolver;
        private float _flashLeft;
        private Vector3 _markerScale = Vector3.one;
        private bool _visible;
        private Vector3 _bodyPos, _bodyScale;
        private float _punchLeft, _bobPhase;

        public int Index => _module.Index;
        public ModuleKind Kind => _module.Kind;
        public bool IsAlive => _module != null && _module.IsAlive;
        public Vector2 Position => transform.position;

        private void Awake()
        {
            if (weakMarker != null) _markerScale = weakMarker.localScale;
            _bodyPos = body.transform.localPosition;
            _bodyScale = body.transform.localScale;
            _bobPhase = Random.value * 6.28f;
        }

        public void Init(ConvoyModule module, DamageResolver resolver, DirectionalSpriteSet sprites)
        {
            _module = module;
            _resolver = resolver;
            _flashLeft = 0f;
            body.SetSet(sprites);
            body.Renderer.color = Color.white;
            if (hpFill != null) hpFill.localScale = Vector3.one;
            gameObject.name = $"Module_{module.Index:00}_{module.Kind}";
            gameObject.SetActive(true);
            SetVisible(false);
        }

        public void ApplyDamage(int amount) => _resolver.ApplyHit(_module.Index, amount);

        public void SetPose(Vector2 position, Vector2 tangent, bool visible)
        {
            transform.localPosition = new Vector3(position.x, position.y, 0f);
            body.SetDirection(tangent);
            // Lower on screen = closer to camera = drawn on top.
            body.Renderer.sortingOrder = 1000 - Mathf.RoundToInt(position.y * 20f);
            SetVisible(visible);
        }

        public void Flash()
        {
            _flashLeft = flashDuration;
            _punchLeft = hitPunchDuration;
        }

        public void ShowDestroyed()
        {
            hitbox.enabled = false;
            gameObject.SetActive(false);
        }

        private void SetVisible(bool visible)
        {
            _visible = visible;
            body.Renderer.enabled = visible;
            if (shadow != null) shadow.enabled = visible;
            if (weakMarker != null) weakMarker.gameObject.SetActive(visible && _module.Kind == ModuleKind.WeakPoint);
            if (hpRoot != null && !visible) hpRoot.SetActive(false);
            hitbox.enabled = visible && IsAlive;
        }

        private void Update()
        {
            if (_visible)
            {
                if (hpRoot != null)
                {
                    var damaged = _module.Hp < _module.MaxHp;
                    if (hpRoot.activeSelf != damaged) hpRoot.SetActive(damaged);
                    if (damaged)
                    {
                        var k = Mathf.Clamp01(_module.Hp / (float)_module.MaxHp);
                        hpFill.localScale = new Vector3(Mathf.MoveTowards(hpFill.localScale.x, k, Time.deltaTime * 3f), 1f, 1f);
                    }
                }
                // engine rumble + squash-and-recover on hit
                var punch = _punchLeft > 0f ? Mathf.Sin(_punchLeft / hitPunchDuration * Mathf.PI) * hitPunch : 0f;
                _punchLeft -= Time.deltaTime;
                body.transform.localPosition = _bodyPos + Vector3.up * (Mathf.Abs(Mathf.Sin(Time.time * bobSpeed + _bobPhase)) * bobHeight);
                body.transform.localScale = new Vector3(_bodyScale.x * (1f + punch), _bodyScale.y * (1f - punch * 0.6f), _bodyScale.z);
            }

            if (_flashLeft > 0f)
            {
                _flashLeft -= Time.deltaTime;
                body.Renderer.color = _flashLeft > 0f ? flashColor : Color.white;
            }

            if (_visible && weakMarker != null && _module.Kind == ModuleKind.WeakPoint)
            {
                var s = 1f + Mathf.Sin(Time.time * markerPulseSpeed) * markerPulseAmount;
                weakMarker.localScale = _markerScale * s;
            }
        }

        public sealed class Factory : PlaceholderFactory<ConvoyModuleView> { }
    }
}
