using System;

namespace Games.Modules.Leaderboard
{
    [Serializable]
    public class LeaderboardSaveData
    {
        public int score;
        public string countryCode;
        public long seasonId;
        public long lastEndedSeasonId;
        public int lastEndedScore;
        public long lastCheckedSeasonId;
        public int seasonIndex = 1;
        public long matchmakingSeasonId;
    }
}
