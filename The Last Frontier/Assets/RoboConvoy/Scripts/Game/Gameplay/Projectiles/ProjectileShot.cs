using UnityEngine;

namespace RoboConvoy
{
    public readonly struct ProjectileShot
    {
        public readonly Vector2 Position;
        public readonly Vector2 Direction;
        public readonly float Speed;
        public readonly int Damage;
        public readonly float Lifetime;

        public ProjectileShot(Vector2 position, Vector2 direction, float speed, int damage, float lifetime)
        {
            Position = position;
            Direction = direction;
            Speed = speed;
            Damage = damage;
            Lifetime = lifetime;
        }
    }
}
