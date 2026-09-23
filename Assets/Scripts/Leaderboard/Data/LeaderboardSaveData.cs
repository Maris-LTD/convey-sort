using System;

namespace MNV
{
    [Serializable]
    public class LeaderboardSaveData
    {
        public int score;
        public long seasonId;
        public long lastEndedSeasonId;
        public int lastEndedScore;
        public long lastCheckedSeasonId;
        public int seasonIndex = 1;
        public long matchmakingSeasonId;
    }
}
