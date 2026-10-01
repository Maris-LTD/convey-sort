using BallSort.Analytics;
using Games.Core.Services;

namespace BallSort
{
    public class GameAnalyticsAdapter : IGameAnalytics
    {
        public void EventJoin(string eventId, bool oncePerSession = false)
        {
            GameFunnelAnalytics.EventJoin(eventId, oncePerSession);
        }

        public void EventComplete(string eventId)
        {
            GameFunnelAnalytics.EventComplete(eventId);
        }
    }
}
