using System.Collections.Generic;
using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public class LevelBalanceStrategyFactory : ILevelBalanceStrategyFactory
    {
        private readonly ColorConfigDb _colorConfigDb;
        private readonly Dictionary<string, ABaseBalanceLevelStrategy> _cache = new();

        public LevelBalanceStrategyFactory(ColorConfigDb colorConfigDb = null)
        {
            _colorConfigDb = colorConfigDb;
        }

        public ABaseBalanceLevelStrategy Resolve(LevelBalanceEntry entry)
        {
            if (entry == null || string.IsNullOrEmpty(entry.StrategyKey)) return null;

            if (!_cache.TryGetValue(entry.StrategyKey, out var strategy))
            {
                strategy = Create(entry.StrategyKey);
                if (strategy == null)
                {
                    if (LevelBalanceLog.Enabled)
                        LevelBalanceLog.Warn($"Không có strategy nào ứng với key '{entry.StrategyKey}'");
                    return null;
                }

                _cache[entry.StrategyKey] = strategy;
            }

            strategy.Init(entry);
            return strategy;
        }

        private ABaseBalanceLevelStrategy Create(string key)
        {
            return key switch
            {
                LevelBalanceStrategyKeys.None => new DontChangeLevelStrategy(),
                LevelBalanceStrategyKeys.Reduce => new ReduceLayerColorStrategy(),
                LevelBalanceStrategyKeys.Random => new RandomLayerStrategy(_colorConfigDb),
                _ => null
            };
        }
    }
}
