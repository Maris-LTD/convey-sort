namespace BallSort.LevelBalance
{
    public interface ILevelBalanceContext
    {
        int Level { get; }
        int AttemptIndex { get; }
        bool IsSessionStart { get; }
    }
}
