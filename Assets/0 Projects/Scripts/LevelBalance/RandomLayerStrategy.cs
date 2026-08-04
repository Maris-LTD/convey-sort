using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public class RandomLayerStrategy : ABaseBalanceLevelStrategy
    {
        private readonly LevelColorSwapper _colorSwapper;
        private readonly LevelLayerShuffler _layerShuffler = new();

        private int _minHolder = RandomLayerToken.DefaultMinHolder;
        private int _maxHolder = RandomLayerToken.DefaultMaxHolder;
        private int _minLayer = RandomLayerToken.DefaultMinLayer;
        private int _maxLayer = RandomLayerToken.DefaultMaxLayer;

        public RandomLayerStrategy(ColorConfigDb colorConfigDb)
        {
            _colorSwapper = new LevelColorSwapper(colorConfigDb);
        }

        public override void Init(LevelBalanceEntry entry)
        {
            if (entry == null) return;

            _minHolder = entry.MinHolder;
            _maxHolder = entry.MaxHolder;
            _minLayer = entry.MinLayer;
            _maxLayer = entry.MaxLayer;
        }

        public override LevelData ResolveLevel(LevelData levelData)
        {
            if (levelData?.holders == null || levelData.holders.Count == 0) return levelData;

            var resolved = LevelDataCloner.Clone(levelData);
            if (resolved == null) return levelData;

            int remapped = _colorSwapper.Swap(resolved);
            int swapped = _layerShuffler.Shuffle(resolved, _minHolder, _maxHolder, _minLayer, _maxLayer);

            if (LevelBalanceLog.Enabled)
                LevelBalanceLog.Log($"Random: đổi {remapped} màu, tráo {swapped} lượt layer");

            return resolved;
        }
    }
}
