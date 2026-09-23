using System;

namespace Games.Modules.Leaderboard
{
    public class DefaultScoreCalculator : IScoreCalculator
    {
        public int GetPoints(bool firstTryWin)
        {
            return LeaderboardScoring.GetPoints(firstTryWin, DateTime.UtcNow);
        }

        public int GetPoints(bool firstTryWin, DateTime utcTime)
        {
            return LeaderboardScoring.GetPoints(firstTryWin, utcTime);
        }
    }
}
