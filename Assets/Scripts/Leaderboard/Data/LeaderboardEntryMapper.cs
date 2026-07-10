using System.Collections.Generic;

namespace MNV
{
    public static class LeaderboardEntryMapper
    {
        public static LeaderboardData ToData(LeaderboardEntry entry)
        {
            return new LeaderboardData
            {
                Rank = entry.Rank,
                UserName = entry.UserName,
                Score = entry.Score,
                Avatar = AvatarDatabase.GetAvatar(entry.AvatarId),
                IsMe = entry.IsMe
            };
        }

        public static List<LeaderboardData> ToDataList(List<LeaderboardEntry> entries)
        {
            var list = new List<LeaderboardData>(entries.Count);
            for (int i = 0; i < entries.Count; i++)
                list.Add(ToData(entries[i]));
            return list;
        }
    }
}
