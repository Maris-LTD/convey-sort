using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public abstract class ABaseBalanceLevelStrategy
    {
        public abstract LevelData ResolveLevel(LevelData levelData);
    }
}