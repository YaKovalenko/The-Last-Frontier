using UnityEngine;

namespace RoboConvoy
{
    public class ConvoyPositions
    {
        private readonly ConvoyController _convoy;
        private readonly LevelDefinition _level;

        public ConvoyPositions(ConvoyController convoy, LevelDefinition level)
        {
            _convoy = convoy;
            _level = level;
        }

        public Vector2 Module(int index) => _convoy.Views[index].Position;

        public bool Exists(int index) => index < _convoy.Views.Count;

        public SpriteRenderer Body(int index) => _convoy.Views[index].BodyRenderer;

        public Vector2 Reactor(float lift) => (Vector2)_level.Reactor.position + Vector2.up * lift;
    }
}
