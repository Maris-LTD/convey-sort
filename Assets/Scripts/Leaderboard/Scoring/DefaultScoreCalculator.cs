using BallSort.Adapter;

namespace MNV
{
    public class DefaultScoreCalculator : IScoreCalculator
    {
        public int GetPoints(bool firstTryWin)
        {
            return firstTryWin
                ? GameConfigAdapter.LeaderboardFirstTryScore
                : GameConfigAdapter.LeaderboardWinScore;
        }
    }
}
