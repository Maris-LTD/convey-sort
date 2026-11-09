using System;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardScore
    {
        private static readonly LeaderboardSave save = new();

        public static int Current => save.Score;

        public static void SetScore(int level)
        {
            save.Score = level;
            save.Save();
        }

        public static void AddWin(bool firstTryWin = false)
        {
            save.Score++;
            save.Save();
        }

        public static void Reset()
        {
            save.Clear();
        }

        public static void EnsureSeason()
        {
        }
    }
}
