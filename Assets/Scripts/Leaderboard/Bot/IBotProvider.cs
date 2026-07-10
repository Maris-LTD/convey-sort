using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace MNV
{
    public interface IBotProvider
    {
        UniTask<List<LeaderboardEntry>> GenerateOpponentsAsync(SeasonInfo season, int count);
    }
}
