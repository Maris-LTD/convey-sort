using UnityEngine;

namespace BallSort
{
    public class InterCadenceTracker : IInterCadenceTracker
    {
        private float _lastShownTime = float.NegativeInfinity;
        private int _lastShownLevel = int.MinValue;

        public bool IsReady(InterAdsConfig config, int level)
        {
            bool secondsOk = Time.realtimeSinceStartup - _lastShownTime >= config.intervalInSeconds;
            bool levelOk = level - _lastShownLevel >= config.intervalInLevel;
            return secondsOk && levelOk;
        }

        public void NotifyShown(int level)
        {
            _lastShownTime = Time.realtimeSinceStartup;
            _lastShownLevel = level;
        }
    }
}
