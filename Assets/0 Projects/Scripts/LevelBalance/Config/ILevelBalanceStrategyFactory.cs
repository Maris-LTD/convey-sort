namespace BallSort.LevelBalance
{
    public interface ILevelBalanceStrategyFactory
    {
        ABaseBalanceLevelStrategy Resolve(LevelBalanceEntry entry);
    }
}
