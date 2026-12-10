using UnityEngine;

namespace RoboConvoy
{
    [CreateAssetMenu(menuName = "RoboConvoy/Directional Sprite Set", fileName = "DirectionalSpriteSet")]
    public sealed class DirectionalSpriteSet : ScriptableObject
    {
        [SerializeField] private Sprite[] frames = new Sprite[DirectionalFrame.Count];
        [Tooltip("Degrees added to the canonical angle (0 = up, clockwise). Art Pack v0.2: 180 (frame 0 faces the camera / down).")]
        [SerializeField] private float angleOffset = 180f;
        [SerializeField] private bool clockwise = true;
        [Tooltip("Optional remap: computed index -> frame index. Leave empty for identity.")]
        [SerializeField] private int[] mapping = new int[0];
        [Range(0f, 10f)] [SerializeField] private float hysteresis = 3f;

        public float AngleOffset => angleOffset;
        public bool Clockwise => clockwise;
        public float Hysteresis => hysteresis;

        public Sprite Get(int index)
        {
            if (mapping != null && mapping.Length == DirectionalFrame.Count) index = mapping[index];
            return frames[index];
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (frames == null || frames.Length != DirectionalFrame.Count)
                Debug.LogWarning($"[DirectionalSpriteSet] {name}: needs exactly 16 frames.", this);
            if (mapping != null && mapping.Length != 0 && mapping.Length != DirectionalFrame.Count)
                Debug.LogWarning($"[DirectionalSpriteSet] {name}: mapping must be empty or 16 entries.", this);
        }
#endif
    }
}
