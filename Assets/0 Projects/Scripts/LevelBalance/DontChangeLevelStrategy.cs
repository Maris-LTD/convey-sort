using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public class DontChangeLevelStrategy : ABaseBalanceLevelStrategy
    {
        public override LevelData ResolveLevel(LevelData levelData)
        {
            return levelData;
        }
    }
}