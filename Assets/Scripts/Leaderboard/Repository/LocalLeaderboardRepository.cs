using System.Collections.Generic;
using BallSort.Adapter;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;

namespace MNV
{
    public class LocalLeaderboardRepository : ILeaderboardRepository
    {
        [Inject] private readonly IBotProvider botProvider;
        [Inject] private readonly IGameUserData userData;
        
        public async UniTask<List<LeaderboardEntry>> LoadAsync(SeasonInfo season, int myScore)
        {
            await UniTask.Delay(300);
            return await BuildBoardAsync(season, myScore);
        }

        public async UniTask<int> GetMyRankAsync(SeasonInfo season, int myScore)
        {
            var provider = Eject.GetService<IBotProvider>() ?? botProvider ?? new RandomBotProvider();
            var opponents = await provider.GenerateOpponentsAsync(season, GameConfigAdapter.LeaderboardBotCount);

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

        private async UniTask<List<LeaderboardEntry>> BuildBoardAsync(SeasonInfo season, int myScore)
        {
            var provider = Eject.GetService<IBotProvider>() ?? botProvider ?? new RandomBotProvider();
            var list = await provider.GenerateOpponentsAsync(season, GameConfigAdapter.LeaderboardBotCount);

            list.Add(new LeaderboardEntry
            {
                UserName = userData?.UserName,
                Score = myScore,
                AvatarId = userData?.AvatarId ?? 0,
                IsMe = true
            });

            list.Sort((a, b) =>
            {
                int cmp = b.Score.CompareTo(a.Score);
                if (cmp != 0) return cmp;
                if (a.IsMe != b.IsMe) return a.IsMe ? -1 : 1;
                return a.UserName.CompareTo(b.UserName);
            });

            for (int i = 0; i < list.Count; i++)
                list[i].Rank = i + 1;

            return list;
        }
    }
}
