namespace Games.Core.Services
{
    public interface IGameAnalytics
    {
        void EventJoin(string eventId, bool oncePerSession = false);
        void EventComplete(string eventId);
    }
}
