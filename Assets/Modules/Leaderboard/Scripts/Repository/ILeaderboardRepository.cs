using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Games.Modules.Leaderboard
{
    public interface ILeaderboardRepository
    {
        UniTask<List<LeaderboardEntry>> LoadAsync(LeaderboardScope scope, int myScore, string playerCountry);
        UniTask<int> GetMyRankAsync(LeaderboardScope scope, int myScore, string playerCountry);
        UniTask<List<LeaderboardEntry>> LoadAsync(SeasonInfo season, int myScore);
        UniTask<int> GetMyRankAsync(SeasonInfo season, int myScore);
        UniTask SyncAsync(SeasonInfo season, int myScore);
    }
}
