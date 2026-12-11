using UnityEngine;
using Zenject;

namespace RoboConvoy
{
    public class EnvironmentCover : IInitializable, ILateTickable
    {
        private readonly Camera _camera;
        private readonly SpriteRenderer _ground;
        private float _fittedSize = -1f, _fittedAspect = -1f;
        private Vector3 _designScale;

        public EnvironmentCover(Camera camera, LevelDefinition level)
        {
            _camera = camera;
            _ground = level.transform.Find("Environment")?.GetComponent<SpriteRenderer>();
        }

        public void Initialize()
        {
            if (_ground != null) _designScale = _ground.transform.localScale;
        }

        public void LateTick()
        {
            if (_ground == null || _ground.sprite == null) return;
            if (Mathf.Approximately(_fittedSize, _camera.orthographicSize) && Mathf.Approximately(_fittedAspect, _camera.aspect)) return;
            (_fittedSize, _fittedAspect) = (_camera.orthographicSize, _camera.aspect);
            Cover();
        }

        private void Cover()
        {
            var size = _ground.sprite.bounds.size;
            var view = new Vector2(_camera.orthographicSize * 2f * _camera.aspect, _camera.orthographicSize * 2f);
            var cover = Mathf.Max(view.x / (size.x * _designScale.x), view.y / (size.y * _designScale.y));
            _ground.transform.localScale = _designScale * Mathf.Max(1f, cover);
        }
    }
}
