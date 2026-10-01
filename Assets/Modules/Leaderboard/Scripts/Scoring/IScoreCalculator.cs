using System;

namespace Games.Modules.Leaderboard
{
    public interface IScoreCalculator
    {
        int GetPoints(bool firstTryWin);
        int GetPoints(bool firstTryWin, DateTime utcTime);
    }
}
