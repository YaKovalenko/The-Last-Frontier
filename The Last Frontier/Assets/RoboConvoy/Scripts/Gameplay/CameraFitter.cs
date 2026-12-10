using UnityEngine;

namespace RoboConvoy
{
    /// <summary>
    /// Keeps a world-space rectangle (route, turret, reactor) fully visible on any portrait aspect
    /// by growing the orthographic size; never stretches the world.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        [SerializeField] private Vector2 center = Vector2.zero;
        [SerializeField] private Vector2 halfExtents = new Vector2(5.2f, 10.4f);

        private Camera _camera;
        private Vector2Int _screen;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Fit();
        }

        private void LateUpdate()
        {
            if (_screen.x != Screen.width || _screen.y != Screen.height) Fit();
        }

        private void Fit()
        {
            _screen = new Vector2Int(Screen.width, Screen.height);
            var aspect = Screen.height > 0 ? Screen.width / (float)Screen.height : 9f / 16f;
            _camera.orthographicSize = Mathf.Max(halfExtents.y, halfExtents.x / aspect);
            transform.position = new Vector3(center.x, center.y, transform.position.z);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(center, halfExtents * 2f);
        }
#endif
    }
}
