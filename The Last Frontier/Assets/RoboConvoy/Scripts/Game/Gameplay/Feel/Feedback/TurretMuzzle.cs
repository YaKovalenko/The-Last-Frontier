using UnityEngine;

namespace RoboConvoy
{
    public class TurretMuzzle
    {
        private readonly TurretView _view;
        private readonly LevelDefinition _level;

        public TurretMuzzle(TurretView view, LevelDefinition level)
        {
            _view = view;
            _level = level;
        }

        public Vector2 Position => _view.MuzzlePosition(_level.TurretPivot.position);
    }
}
