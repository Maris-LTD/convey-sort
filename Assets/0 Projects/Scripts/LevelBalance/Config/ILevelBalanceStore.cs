using BallSort.GameData;

namespace BallSort.LevelBalance
{
    public interface ILevelBalanceStore
    {
        bool TryLoad(int level, out LevelBalanceSnapshot snapshot);
        void Save(int level, int attemptIndex, LevelData levelData);
        void Clear();
    }
}
