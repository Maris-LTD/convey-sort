using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public static class LevelBalanceServiceFactory
    {
        public static LevelBalanceService CreateRemote(ColorConfigDb colorConfigDb, ILevelBalanceContext context,
            ILevelBalanceStore store)
        {
            return new LevelBalanceService(
                new RemoteLevelBalanceConfigSource(),
                new LevelBalanceConfigParser(),
                new LevelBalanceStrategyFactory(colorConfigDb),
                context,
                store);
        }
    }
}
