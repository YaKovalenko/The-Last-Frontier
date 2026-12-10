using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    /// <summary>Visual + hitbox of one module. Damage is forwarded to DamageResolver (single hit pipeline).</summary>
    public sealed class ConvoyModuleView : MonoBehaviour, IDamageable
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Collider2D hitbox;
        [SerializeField] private GameObject weakMarker;
        [SerializeField] private float flashDuration = 0.08f;
        [SerializeField] private Color flashColor = new Color(1f, 0.55f, 0.55f);

        private ConvoyModule _module;
        private DamageResolver _resolver;
        private float _flashLeft;

        public int Index => _module.Index;
        public bool IsAlive => _module != null && _module.IsAlive;

        public void Init(ConvoyModule module, DamageResolver resolver)
        {
            _module = module;
            _resolver = resolver;
            _flashLeft = 0f;
            body.color = Color.white;
            if (weakMarker != null) weakMarker.SetActive(module.Kind == ModuleKind.WeakPoint);
            gameObject.name = $"Module_{module.Index:00}_{module.Kind}";
            gameObject.SetActive(true);
            SetVisible(false);
        }

        public void ApplyDamage(int amount) => _resolver.ApplyHit(_module.Index, amount);

        public void SetPose(Vector2 position, Vector2 tangent, bool visible)
        {
            transform.localPosition = position;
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
            body.enabled = visible;
            if (weakMarker != null) weakMarker.SetActive(visible && _module.Kind == ModuleKind.WeakPoint);
            hitbox.enabled = visible && IsAlive;
        }

        private void Update()
        {
            if (_flashLeft <= 0f) return;
            _flashLeft -= Time.deltaTime;
            body.color = _flashLeft > 0f ? flashColor : Color.white;
        }

        public sealed class Factory : PlaceholderFactory<ConvoyModuleView> { }
    }
}
