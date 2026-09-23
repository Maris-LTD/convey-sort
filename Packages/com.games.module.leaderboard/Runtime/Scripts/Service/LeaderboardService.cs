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

        private IBotConfig config;

        [Inject] private readonly IRewardGranter rewardGranter;
        [Inject] private readonly IGameAnalytics analytics;
        [Inject] private readonly IGameRemoteConfig remoteConfig;
        private static readonly LeaderboardSave save = new();

        public SeasonInfo CurrentSeason => provider.GetCurrentSeason();

        public async UniTask<SeasonIntro> PrepareSeasonAsync()
        {
            config.GetDifficultyConfig();
            
            LeaderboardScore.EnsureSeason();

            var intro = new SeasonIntro();
            var data = save;

            if (data.LastEndedSeasonId == 0)
                return intro;

            intro.IsNewSeason = true;

            SeasonInfo ended = provider.GetSeasonById(data.LastEndedSeasonId);
            int rank = await repository.GetMyRankAsync(ended, data.LastEndedScore);
            intro.RewardRank = rank;

            if (LeaderboardRewardConfig.HasReward(remoteConfig, rank))
            {
                intro.HasReward = true;
                intro.Rewards = LeaderboardRewardConfig.GetReward(remoteConfig, rank).ToRewardDataArray();
            }
            else
            {
                ClearPending();
            }

            return intro;
        }

        public void ClaimSeasonReward(RewardData[] rewards)
        {

            var data = save;
            bool hadPendingSeason = data != null && data.LastEndedSeasonId != 0;

            if (rewards != null)
                rewardGranter?.GrantAll(rewards, LeaderboardIds.Source, true);

            ClearPending();


            if (hadPendingSeason && rewards != null && rewards.Length > 0)
                analytics?.EventComplete(LeaderboardIds.WeeklyRewardEvent);
        }

        public UniTask<List<LeaderboardEntry>> LoadBoardAsync()
        {
            return repository.LoadAsync(provider.GetCurrentSeason(), LeaderboardScore.Current);
        }

        public async UniTask<List<LeaderboardEntry>> FindOpponentsAsync()
        {
            await UniTask.Delay(1200);
            return await repository.LoadAsync(provider.GetCurrentSeason(), LeaderboardScore.Current);
        }

        public UniTask<List<LeaderboardEntry>> LoadEndedBoardAsync()
        {
            var data = save;
            if (data == null || data.LastEndedSeasonId == 0)
                return LoadBoardAsync();

            SeasonInfo ended = provider.GetSeasonById(data.LastEndedSeasonId);
            return repository.LoadAsync(ended, data.LastEndedScore);
        }

        private static void ClearPending()
        {
            var data = save;
            data.LastEndedSeasonId = 0;
            data.LastEndedScore = 0;
            data.Save();
        }

        public void Register(IScope scope)
        {
            // Construct here (not Awake): EjectScope.Awake runs Register before this component's Awake.
            provider = new WeeklySeasonProvider();
            repository = new LocalLeaderboardRepository();
            config = new BotConfig();
            
            scope.Register<IBotProvider>(new RandomBotProvider());
            scope.Register<IBotConfig>(config);
            scope.Register<IBotStorage>(new LocalBotStorage());
            scope.Register<ILeaderboardService>(this);
            scope.Register<ISeasonProvider>(provider);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<ILeaderboardService>();
            scope.Unregister<ISeasonProvider>();
            scope.Unregister<IBotProvider>();
            scope.Unregister<IBotConfig>();
            scope.Unregister<IBotStorage>();
        }
    }
}
