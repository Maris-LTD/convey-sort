using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public abstract class ABaseBalanceLevelStrategy
    {
        public virtual void Init(LevelBalanceEntry entry)
        {
        }

        public abstract LevelData ResolveLevel(LevelData levelData);
    }
}