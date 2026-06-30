namespace BallSort
{
    public interface IAdsUserContext
    {
        string Segment { get; }
        bool IsIapUser { get; }
        int Level { get; }
    }
}
