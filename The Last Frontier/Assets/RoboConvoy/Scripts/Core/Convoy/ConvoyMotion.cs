namespace RoboConvoy
{
    public class ConvoyMotion
    {
        public float HeadDistance { get; private set; }
        public float Speed { get; private set; }
        private readonly float _baseSpeed;
        private readonly float _startHead;
        public float Spacing { get; }
        public float PathLength { get; }

        public ConvoyMotion(float pathLength, float speed, float spacing, float startHeadDistance = 0f)
        {
            PathLength = pathLength;
            Speed = speed;
            Spacing = spacing;
            HeadDistance = startHeadDistance;
            _baseSpeed = speed;
            _startHead = startHeadDistance;
        }

        public void Restart(float speedMultiplier = 1f)
        {
            HeadDistance = _startHead;
            Speed = _baseSpeed * speedMultiplier;
        }

        public void Tick(float dt) => HeadDistance += Speed * dt;

        public float DistanceOf(int index) => HeadDistance - index * Spacing;

        public bool IsBeforeEntry(int index) => DistanceOf(index) < 0f;

        public bool HasReachedEnd(int index) => DistanceOf(index) >= PathLength;
    }
}
