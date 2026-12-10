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

        private ConvoyModule _module;
        private DamageResolver _resolver;
        private float _flashLeft;
        private Vector3 _markerScale = Vector3.one;
        private bool _visible;

        public int Index => _module.Index;
        public bool IsAlive => _module != null && _module.IsAlive;
        public Vector2 Position => transform.position;

        private void Awake()
        {
            if (weakMarker != null) _markerScale = weakMarker.localScale;
        }

        public void Init(ConvoyModule module, DamageResolver resolver, DirectionalSpriteSet sprites)
        {
            _module = module;
            _resolver = resolver;
            _flashLeft = 0f;
            body.SetSet(sprites);
            body.Renderer.color = Color.white;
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

        public void Flash() => _flashLeft = flashDuration;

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
            hitbox.enabled = visible && IsAlive;
        }

        private void Update()
        {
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
