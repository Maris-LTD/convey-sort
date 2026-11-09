using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Games.Core.Economy;

namespace Games.Modules.Leaderboard
{
    public interface ILeaderboardService
    {
        string PlayerCountry { get; set; }
        int PlayerScore { get; }
        void SetPlayerScore(int score);

        UniTask<List<LeaderboardEntry>> LoadBoardAsync(LeaderboardScope scope = LeaderboardScope.Global);
        UniTask<int> GetMyRankAsync(LeaderboardScope scope = LeaderboardScope.Global);

        SeasonInfo CurrentSeason { get; }
        UniTask<SeasonIntro> PrepareSeasonAsync();
        void ClaimSeasonReward(RewardData[] rewards);
        UniTask<List<LeaderboardEntry>> FindOpponentsAsync();
        UniTask<List<LeaderboardEntry>> LoadEndedBoardAsync();
    }
}
