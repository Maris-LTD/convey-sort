using System.Collections.Generic;
using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public interface ILevelBalanceService
    {
        LevelData ResolveLevel(LevelData levelData)
        {
            return levelData;
        }
    }

    public class LevelBalanceService : ILevelBalanceService
    {
        private readonly List<ABaseBalanceLevelStrategy> _strategies;
        
        public LevelBalanceService(ColorConfigDb colorConfigDb = null)
        {
            _strategies = new()
            {
                new DontChangeLevelStrategy(),
                new RandomLayerStrategy(colorConfigDb),
                new ReduceLayerColorStrategy(new List<int> { 1, 1 }, new List<int> { 1, 2 }),
            };
        }


        public LevelData ResolveLevel(LevelData levelData)
        {
            var strategy = ResolveStrategy();
            return strategy.ResolveLevel(levelData);
        }
        
        private ABaseBalanceLevelStrategy ResolveStrategy()
        {
            return _strategies[0];
        }
    }
}