using System.Collections.Generic;
using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public class ReduceLayerColorStrategy : ABaseBalanceLevelStrategy
    {
        private const int FullColorSetSize = 8;

        private readonly List<int> _colorReductionPerLayer;
        private readonly List<int> _completedColorsPerLayer;
        private readonly LayerColorBalancer _balancer = new(FullColorSetSize);

        public ReduceLayerColorStrategy(List<int> colorReductionPerLayer, List<int> completedColorsPerLayer)
        {
            _colorReductionPerLayer = colorReductionPerLayer;
            _completedColorsPerLayer = completedColorsPerLayer;
        }

        public override LevelData ResolveLevel(LevelData levelData)
        {
            if (levelData?.holders == null || levelData.holders.Count == 0) return levelData;
            if (!HasAnyTarget(_colorReductionPerLayer) && !HasAnyTarget(_completedColorsPerLayer)) return levelData;

            return _balancer.Run(levelData, _colorReductionPerLayer, _completedColorsPerLayer);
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
