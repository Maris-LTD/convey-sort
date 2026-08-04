using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public class RandomLayerStrategy : ABaseBalanceLevelStrategy
    {
        private readonly LevelColorSwapper _colorSwapper;
        private readonly LevelLayerShuffler _layerShuffler = new();

        private readonly int _minHolder;
        private readonly int _maxHolder;
        private readonly int _minLayer;
        private readonly int _maxLayer;

        public RandomLayerStrategy(ColorConfigDb colorConfigDb, int minHolder = 2, int maxHolder = 4,
            int minLayer = 1, int maxLayer = 4)
        {
            _colorSwapper = new LevelColorSwapper(colorConfigDb);
            _minHolder = minHolder;
            _maxHolder = maxHolder;
            _minLayer = minLayer;
            _maxLayer = maxLayer;
        }

        public override LevelData ResolveLevel(LevelData levelData)
        {
            if (levelData?.holders == null || levelData.holders.Count == 0) return levelData;

            var resolved = LevelDataCloner.Clone(levelData);
            if (resolved == null) return levelData;

            _colorSwapper.Swap(resolved);
            _layerShuffler.Shuffle(resolved, _minHolder, _maxHolder, _minLayer, _maxLayer);

            return resolved;
        }
    }
}
