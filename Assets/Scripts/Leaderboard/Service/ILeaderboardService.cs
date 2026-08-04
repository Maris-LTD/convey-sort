using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace MNV
{
    public interface ILeaderboardService
    {
        SeasonInfo CurrentSeason { get; }

        UniTask<SeasonIntro> PrepareSeasonAsync();
        void ClaimSeasonReward(RewardData[] rewards);

        UniTask<List<LeaderboardEntry>> LoadBoardAsync();
        UniTask<List<LeaderboardEntry>> FindOpponentsAsync();

        /// <summary>
        /// Bảng xếp hạng của mùa vừa kết thúc
        /// </summary>
        UniTask<List<LeaderboardEntry>> LoadEndedBoardAsync();
    }
}
