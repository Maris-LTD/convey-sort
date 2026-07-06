using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using UnityEngine;

namespace MNV
{
    public class LeaderboardService : MonoBehaviour, IEjectable, ILeaderboardService
    {
        private ISeasonProvider provider;
        private ILeaderboardRepository repository;

        private IBotConfig config;

        public SeasonInfo CurrentSeason => provider.GetCurrentSeason();

        public async UniTask<SeasonIntro> PrepareSeasonAsync()
        {
            Debug.Log("PrepareSeasonAsync");

            config.GetDifficultyConfig();
            
            LeaderboardScore.EnsureSeason();

            var intro = new SeasonIntro();
            var data = UserData.Data;

            if (data.lastEndedSeasonId == 0)
                return intro;

            intro.IsNewSeason = true;

            SeasonInfo ended = provider.GetSeasonById(data.lastEndedSeasonId);
            int rank = await repository.GetMyRankAsync(ended, data.lastEndedScore);
            intro.RewardRank = rank;

            if (LeaderboardRewardConfig.HasReward(rank))
            {
                intro.HasReward = true;
                intro.Rewards = LeaderboardRewardConfig.GetReward(rank).ToRewardDataArray();
            }
            else
            {
                ClearPending();
            }

            return intro;
        }

        public void ClaimSeasonReward(RewardData[] rewards)
        {
            Debug.Log("ClaimSeasonReward");
            if (rewards != null)
                RewardGranter.GrantAll(rewards);

            ClearPending();
        }

        public UniTask<List<LeaderboardEntry>> LoadBoardAsync()
        {
            Debug.Log("LoadBoardAsync");
            return repository.LoadAsync(provider.GetCurrentSeason(), LeaderboardScore.Current);
        }

        public async UniTask<List<LeaderboardEntry>> FindOpponentsAsync()
        {
            Debug.Log("FindOpponentsAsync");
            await UniTask.Delay(1200);
            return await repository.LoadAsync(provider.GetCurrentSeason(), LeaderboardScore.Current);
        }

        private static void ClearPending()
        {
            var data = UserData.Data;
            data.lastEndedSeasonId = 0;
            data.lastEndedScore = 0;
            UserData.Save();
        }

        public void Register(IScope scope)
        {
            // Construct here (not Awake): EjectScope.Awake runs Register before this component's Awake.
            provider = new WeeklySeasonProvider();
            repository = new LocalLeaderboardRepository();
            config = new BotConfig();
            
            scope.Register<IBotProvider>(new RandomBotProvider());
            scope.Register<IBotConfig>(config);
            scope.Register<ILeaderboardService>(this);
            scope.Register<ISeasonProvider>(provider);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<ILeaderboardService>();
            scope.Unregister<ISeasonProvider>();
            scope.Unregister<IBotProvider>();
            scope.Unregister<IBotConfig>();
        }
    }
}
