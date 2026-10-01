using System.Collections.Generic;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardTestData
    {
        public static List<LeaderboardData> GenerateFakeData(IAvatarProvider avatars)
        {
            List<LeaderboardData> list = new();
            for (int i = 0; i < 1000; i++)
            {
                list.Add(new LeaderboardData
                {
                    UserName = $"Player {i + 1}",
                    Score = Random.Range(0, 100000),
                    Avatar = avatars?.GetAvatar(Random.Range(1, 11))
                });
            }
            list.Sort((a, b) => b.Score.CompareTo(a.Score));
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Rank = i + 1;
            }
            list[49].IsMe = true;
            list[49].UserName = "Me";
            return list;
        }
    }
}
