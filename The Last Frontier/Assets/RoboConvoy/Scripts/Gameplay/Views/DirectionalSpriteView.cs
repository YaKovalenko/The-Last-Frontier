using UnityEngine;

namespace RoboConvoy
{
    /// <summary>Picks a sprite frame from a direction. Never rotates the transform.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DirectionalSpriteView : MonoBehaviour
    {
        [SerializeField] private DirectionalSpriteSet set;
        [SerializeField] private SpriteRenderer target;

        private int _index = -1;

        public SpriteRenderer Renderer => target;

        public void SetSet(DirectionalSpriteSet value)
        {
            set = value;
            _index = -1;
        }

        public void SetDirection(Vector2 direction)
        {
            if (set == null) return;
            var next = DirectionalFrame.IndexWithHysteresis(direction, set.AngleOffset, set.Clockwise, _index, set.Hysteresis);
            if (next == _index) return;
            _index = next;
            target.sprite = set.Get(next);
        }

        private void Reset() => target = GetComponent<SpriteRenderer>();
    }
}
