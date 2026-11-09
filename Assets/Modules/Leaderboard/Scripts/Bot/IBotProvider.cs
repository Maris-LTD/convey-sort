using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Games.Modules.Leaderboard
{
    public interface IBotProvider
    {
        UniTask<List<LeaderboardEntry>> GenerateOpponentsAsync(LeaderboardScope scope, int count, int playerLevel, string playerCountry);
        UniTask<List<LeaderboardEntry>> GenerateOpponentsAsync(SeasonInfo season, int count);
    }
}
