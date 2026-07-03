using System.Collections.Generic;

namespace MNV
{
    public interface IBotProvider
    {
        List<LeaderboardEntry> GenerateOpponents(SeasonInfo season, int count);
    }
}
