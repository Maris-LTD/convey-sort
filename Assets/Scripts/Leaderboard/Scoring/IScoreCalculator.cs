using System;

namespace MNV
{
    public interface IScoreCalculator
    {
        int GetPoints(bool firstTryWin);
        int GetPoints(bool firstTryWin, DateTime utcTime);
    }
}
