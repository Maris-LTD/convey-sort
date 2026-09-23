using System;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardScoring
    {
        public const int NormalWinScore = 10;
        public const int FirstTryWinScore = 20;

        public static int GetPoints(bool firstTryWin, DateTime utcTime)
        {
            int baseScore = firstTryWin ? FirstTryWinScore : NormalWinScore;

            if (utcTime.DayOfWeek == DayOfWeek.Saturday || utcTime.DayOfWeek == DayOfWeek.Sunday)
            {
                return baseScore * 2;
            }
            return baseScore;
        }
    }
}
