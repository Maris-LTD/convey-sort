using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardService : MonoBehaviour, IEjectable, ILeaderboardService
    {
        private ISeasonProvider provider;
        private ILeaderboardRepository repository;

        [Inject] private readonly IRewardGranter rewardGranter;
        [Inject] private readonly IGameAnalytics analytics;
        [Inject] private readonly IGameRemoteConfig remoteConfig;
        private static readonly LeaderboardSave save = new();

        public string PlayerCountry
        {
            get => save.CountryCode;
            set => save.CountryCode = value;
        }

        public int PlayerScore => LeaderboardScore.Current;

        public void SetPlayerScore(int score)
        {
            LeaderboardScore.SetScore(score);
        }

        public SeasonInfo CurrentSeason => provider != null ? provider.GetCurrentSeason() : new SeasonInfo();

        public UniTask<List<LeaderboardEntry>> LoadBoardAsync(LeaderboardScope scope = LeaderboardScope.Global)
        {
            var repo = repository ?? new LocalLeaderboardRepository();
            return repo.LoadAsync(scope, PlayerScore, PlayerCountry);
        }

        public UniTask<int> GetMyRankAsync(LeaderboardScope scope = LeaderboardScope.Global)
        {
            var repo = repository ?? new LocalLeaderboardRepository();
            return repo.GetMyRankAsync(scope, PlayerScore, PlayerCountry);
        }

        public UniTask<SeasonIntro> PrepareSeasonAsync()
        {
            return UniTask.FromResult(new SeasonIntro
            {
                IsNewSeason = false,
                HasReward = false,
                RewardRank = 0
            });
        }

        public void ClaimSeasonReward(RewardData[] rewards)
        {
            var data = save;
            data.LastEndedSeasonId = 0;
            data.LastEndedScore = 0;
            data.Save();
        }

        public UniTask<List<LeaderboardEntry>> FindOpponentsAsync()
        {
            return LoadBoardAsync(LeaderboardScope.Global);
        }

        public UniTask<List<LeaderboardEntry>> LoadEndedBoardAsync()
        {
            return LoadBoardAsync(LeaderboardScope.Global);
        }

        public void Register(IScope scope)
        {
            provider = new WeeklySeasonProvider();
            repository = new LocalLeaderboardRepository();

            scope.Register<IBotProvider>(new RandomBotProvider());
            scope.Register<IBotConfig>(new BotConfig());
            scope.Register<IBotStorage>(new LocalBotStorage());
            scope.Register<ILeaderboardRepository>(repository);
            scope.Register<ILeaderboardService>(this);
            scope.Register<ISeasonProvider>(provider);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<ILeaderboardService>();
            scope.Unregister<ILeaderboardRepository>();
            scope.Unregister<ISeasonProvider>();
            scope.Unregister<IBotProvider>();
            scope.Unregister<IBotConfig>();
            scope.Unregister<IBotStorage>();
        }
    }
}
