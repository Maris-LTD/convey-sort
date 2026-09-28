namespace Games.Modules.Ads
{
    public interface IAdsUserContext
    {
        string Segment { get; }
        bool IsIapUser { get; }
        int Level { get; }
        int SessionId { get; }
        int SessionOfDay { get; }
        double SessionSeconds { get; }
    }
}
