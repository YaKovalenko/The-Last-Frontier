namespace RoboConvoy
{
    public class FireCooldown
    {
        private readonly float _interval;
        private float _remaining;

        public FireCooldown(float fireRate) => _interval = 1f / fireRate;

        public float Remaining => _remaining;

        public int Tick(float dt, bool triggerHeld)
        {
            _remaining -= dt;
            if (!triggerHeld)
            {
                if (_remaining < 0f) _remaining = 0f;
                return 0;
            }

            var shots = 0;
            while (_remaining <= 0f)
            {
                shots++;
                _remaining += _interval;
            }
            return shots;
        }

        public void Reset() => _remaining = 0f;
    }
}
