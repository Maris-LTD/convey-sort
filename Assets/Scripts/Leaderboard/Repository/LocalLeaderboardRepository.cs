using System.Collections.Generic;
using BallSort.Adapter;
using Cysharp.Threading.Tasks;

namespace MNV
{
    public class LocalLeaderboardRepository : ILeaderboardRepository
    {
        private readonly IBotProvider botProvider;

        public LocalLeaderboardRepository(IBotProvider botProvider)
        {
            this.botProvider = botProvider;
        }

        public async UniTask<List<LeaderboardEntry>> LoadAsync(SeasonInfo season, int myScore)
        {
            await UniTask.Delay(300);
            return BuildBoard(season, myScore);
        }

        public async UniTask<int> GetMyRankAsync(SeasonInfo season, int myScore)
        {
            await UniTask.CompletedTask;

            var opponents = botProvider.GenerateOpponents(season, GameConfigAdapter.LeaderboardBotCount);

            int rank = 1;
            for (int i = 0; i < opponents.Count; i++)
            {
                if (opponents[i].Score > myScore)
                    rank++;
            }

            return rank;
        }

        public UniTask SyncAsync(SeasonInfo season, int myScore)
        {
            return UniTask.CompletedTask;
        }

        private List<LeaderboardEntry> BuildBoard(SeasonInfo season, int myScore)
        {
            var list = botProvider.GenerateOpponents(season, GameConfigAdapter.LeaderboardBotCount);

            list.Add(new LeaderboardEntry
            {
                UserName = UserData.UserName,
                Score = myScore,
                AvatarId = UserData.Data.avatarId,
                IsMe = true
            });

            list.Sort((a, b) => b.Score.CompareTo(a.Score));

            for (int i = 0; i < list.Count; i++)
                list[i].Rank = i + 1;

            return list;
        }
    }
}
