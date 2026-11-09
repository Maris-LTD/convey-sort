using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class LocalLeaderboardRepository : ILeaderboardRepository
    {
        [Inject] private readonly IBotProvider botProvider;
        [Inject] private readonly IGameUserData userData;

        public async UniTask<List<LeaderboardEntry>> LoadAsync(LeaderboardScope scope, int myScore, string playerCountry)
        {
            var provider = Eject.GetService<IBotProvider>() ?? botProvider ?? new RandomBotProvider();
            var list = await provider.GenerateOpponentsAsync(
                scope,
                LeaderboardRemoteConfig.BotCount,
                myScore,
                playerCountry);

            var user = Eject.GetService<IGameUserData>() ?? userData;
            list.Add(new LeaderboardEntry
            {
                UserName = user?.UserName ?? "You",
                Score = myScore,
                AvatarId = user?.AvatarId ?? 0,
                CountryCode = playerCountry,
                IsMe = true
            });

            SortAndAssignRanks(list);
            return list;
        }

        public async UniTask<int> GetMyRankAsync(LeaderboardScope scope, int myScore, string playerCountry)
        {
            var list = await LoadAsync(scope, myScore, playerCountry);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].IsMe)
                    return list[i].Rank;
            }
            return 1;
        }

        public UniTask<List<LeaderboardEntry>> LoadAsync(SeasonInfo season, int myScore)
        {
            return LoadAsync(LeaderboardScope.Global, myScore, CountryHelper.DefaultCountry);
        }

        public UniTask<int> GetMyRankAsync(SeasonInfo season, int myScore)
        {
            return GetMyRankAsync(LeaderboardScope.Global, myScore, CountryHelper.DefaultCountry);
        }

        public UniTask SyncAsync(SeasonInfo season, int myScore)
        {
            return UniTask.CompletedTask;
        }

        private static void SortAndAssignRanks(List<LeaderboardEntry> list)
        {
            list.Sort((a, b) =>
            {
                int cmp = b.Score.CompareTo(a.Score);
                if (cmp != 0) return cmp;
                if (a.IsMe != b.IsMe) return a.IsMe ? -1 : 1;
                return string.CompareOrdinal(a.UserName, b.UserName);
            });

            for (int i = 0; i < list.Count; i++)
                list[i].Rank = i + 1;
        }
    }
}
