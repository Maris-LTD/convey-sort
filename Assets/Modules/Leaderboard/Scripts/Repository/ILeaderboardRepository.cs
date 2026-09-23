using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Games.Modules.Leaderboard
{
    // Swappable backend gateway (local now, server later). All backend I/O goes through here.
    public interface ILeaderboardRepository
    {
        UniTask<List<LeaderboardEntry>> LoadAsync(SeasonInfo season, int myScore);
        UniTask<int> GetMyRankAsync(SeasonInfo season, int myScore);
        UniTask SyncAsync(SeasonInfo season, int myScore);
    }
}
