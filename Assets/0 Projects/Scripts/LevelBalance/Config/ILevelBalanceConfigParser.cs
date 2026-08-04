namespace BallSort.LevelBalance
{
    public interface ILevelBalanceConfigParser
    {
        LevelBalanceConfig Parse(string raw);
    }
}
