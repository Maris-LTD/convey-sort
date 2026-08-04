using System.Collections.Generic;
using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public class ReduceLayerColorStrategy : ABaseBalanceLevelStrategy
    {
        private const int FullColorSetSize = 8;

        private readonly LayerColorBalancer _balancer = new(FullColorSetSize);

        private List<int> _colorReductionPerLayer;
        private List<int> _completedColorsPerLayer;

        public override void Init(LevelBalanceEntry entry)
        {
            if (entry == null) return;

            _colorReductionPerLayer = entry.ColorReductionPerLayer;
            _completedColorsPerLayer = entry.CompletedColorsPerLayer;
        }

        public override LevelData ResolveLevel(LevelData levelData)
        {
            if (levelData?.holders == null || levelData.holders.Count == 0) return levelData;
            if (!HasAnyTarget(_colorReductionPerLayer) && !HasAnyTarget(_completedColorsPerLayer)) return levelData;

            var resolved = _balancer.Run(levelData, _colorReductionPerLayer, _completedColorsPerLayer);

            if (LevelBalanceLog.Enabled)
            {
                if (_balancer.LastCost > 0)
                    LevelBalanceLog.Warn($"Reduce: chưa đạt mục tiêu, cost còn {_balancer.LastCost}");
                else
                    LevelBalanceLog.Log("Reduce: đạt đủ mục tiêu của mọi layer");
            }

            return resolved;
        }

        private static bool HasAnyTarget(List<int> values)
        {
            if (values == null) return false;

            for (int i = 0; i < values.Count; i++)
            {
                if (values[i] > 0) return true;
            }
            return false;
        }
    }
}
