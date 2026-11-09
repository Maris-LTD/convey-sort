using System.Collections.Generic;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardEntryMapper
    {
        public static LeaderboardData ToData(LeaderboardEntry entry, IAvatarProvider avatars)
        {
            return new LeaderboardData
            {
                Rank = entry.Rank,
                UserName = entry.UserName,
                Score = entry.Score,
                Avatar = avatars?.GetAvatar(entry.AvatarId),
                CountryCode = entry.CountryCode,
                IsMe = entry.IsMe
            };
        }

        public static List<LeaderboardData> ToDataList(List<LeaderboardEntry> entries, IAvatarProvider avatars)
        {
            var list = new List<LeaderboardData>(entries.Count);
            for (int i = 0; i < entries.Count; i++)
                list.Add(ToData(entries[i], avatars));
            return list;
        }
    }
}
