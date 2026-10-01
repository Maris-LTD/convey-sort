using UnityEngine;

namespace Games.Modules.Ads
{
    public class InterCadenceTracker : IInterCadenceTracker, IInterCadenceInspector
    {
        private const int NoSession = int.MinValue;

        private float _lastShownTime;
        private int _lastShownLevel;
        private int _lastShownSessionId = NoSession;

        public bool HasEverShown => _lastShownSessionId != NoSession;

        public int LastShownLevel => _lastShownLevel;

        public float SecondsSinceShown =>
            HasEverShown ? Time.realtimeSinceStartup - _lastShownTime : float.PositiveInfinity;

        public bool IsReady(InterAdsConfig config, IAdsUserContext user)
        {
            return RemainingLevels(config, user) <= 0 && RemainingSeconds(config, user) <= 0f;
        }

        public void NotifyShown(IAdsUserContext user)
        {
            _lastShownTime = Time.realtimeSinceStartup;
            _lastShownLevel = user.Level;
            _lastShownSessionId = user.SessionId;
        }

        public bool HasShownInSession(IAdsUserContext user) => _lastShownSessionId == user.SessionId;

        public float RequiredSeconds(InterAdsConfig config, IAdsUserContext user)
        {
            return HasShownInSession(user) ? config.intervalInSeconds : FirstWaitSeconds(config, user.SessionOfDay);
        }

        public float RemainingSeconds(InterAdsConfig config, IAdsUserContext user)
        {
            if (!HasShownInSession(user))
                return (float)(FirstWaitSeconds(config, user.SessionOfDay) - user.SessionSeconds);

            return config.intervalInSeconds - SecondsSinceShown;
        }

        public int RemainingLevels(InterAdsConfig config, IAdsUserContext user)
        {
            return config.intervalInLevel - (user.Level - _lastShownLevel);
        }

        public void Reset()
        {
            _lastShownTime = 0f;
            _lastShownLevel = 0;
            _lastShownSessionId = NoSession;
        }

        private static float FirstWaitSeconds(InterAdsConfig config, int sessionOfDay)
        {
            var special = config.specialFirstWaitBySessions;
            if (special != null && special.TryGetValue(sessionOfDay, out var seconds))
                return seconds;

            return config.intervalInSeconds;
        }
    }
}
