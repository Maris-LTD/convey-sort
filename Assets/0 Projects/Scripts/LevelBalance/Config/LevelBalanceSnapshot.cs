using System;
using BallSort.GameData;

namespace BallSort.LevelBalance
{
    [Serializable]
    public class LevelBalanceSnapshot
    {
        public int level;
        public int attemptIndex;
        public LevelData levelData;
    }
}
