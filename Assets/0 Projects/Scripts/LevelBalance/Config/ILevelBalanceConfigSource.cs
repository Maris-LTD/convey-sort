namespace BallSort.LevelBalance
{
    public interface ILevelBalanceConfigSource
    {
        string GetRawConfig();

        int Version => 0;
    }
}
