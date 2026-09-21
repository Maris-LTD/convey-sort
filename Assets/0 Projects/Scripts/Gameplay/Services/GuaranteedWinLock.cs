namespace BallSort.Gameplay.Services
{
    public class GuaranteedWinLock
    {
        private float _remaining;
        private bool _armed;

        public bool IsCancelled { get; private set; }

        public void Arm(float timeout)
        {
            _armed = timeout > 0f;
            _remaining = timeout;
        }

        public void Disarm()
        {
            _armed = false;
            _remaining = 0f;
        }

        public bool Tick(float deltaTime)
        {
            if (!_armed) return false;

            _remaining -= deltaTime;
            if (_remaining > 0f) return false;

            _armed = false;
            IsCancelled = true;
            return true;
        }

        public void Reset()
        {
            _armed = false;
            _remaining = 0f;
            IsCancelled = false;
        }
    }
}
