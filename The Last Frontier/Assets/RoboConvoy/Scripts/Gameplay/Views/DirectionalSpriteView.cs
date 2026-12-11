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

        /// <summary>Shows a specific frame (callers that pick frames themselves, e.g. the turret head).</summary>
        public void SetFrame(int index)
        {
            if (set == null || index == _index) return;
            _index = index;
            target.sprite = set.Get(index);
        }

        public void SetDirection(Vector2 direction)
        {
            if (set == null) return;
            var next = DirectionalFrame.IndexWithHysteresis(direction, set.AngleOffset, set.Clockwise, _index, set.Hysteresis);
            if (next == _index) return;
            _index = next;
            target.sprite = set.Get(next);
        }

        /// <summary>
        /// Shows the nearest frame, then rotates by the leftover angle (at most about half a step) so the
        /// drawn barrel points exactly along the direction instead of in 22.5° jumps.
        /// </summary>
        public void SetDirectionExact(Vector2 direction)
        {
            if (set == null || direction.sqrMagnitude < 1e-8f) return;
            SetDirection(direction);
            var residual = Mathf.DeltaAngle(_index * DirectionalFrame.Step, DirectionalFrame.Angle(direction, set.AngleOffset, set.Clockwise));
            transform.localRotation = Quaternion.Euler(0f, 0f, set.Clockwise ? -residual : residual);
        }

        private void Reset() => target = GetComponent<SpriteRenderer>();
    }
}
