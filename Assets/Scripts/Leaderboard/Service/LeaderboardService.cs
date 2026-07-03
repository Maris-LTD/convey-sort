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

        private void Awake()
        {
            provider = new WeeklySeasonProvider();
            repository = new LocalLeaderboardRepository(new RandomBotProvider());
        }

        public SeasonInfo CurrentSeason => provider.GetCurrentSeason();

        public async UniTask<SeasonIntro> PrepareSeasonAsync()
        {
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
            if (rewards != null)
                RewardGranter.GrantAll(rewards);

            ClearPending();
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

        private static void ClearPending()
        {
            var data = UserData.Data;
            data.lastEndedSeasonId = 0;
            data.lastEndedScore = 0;
            UserData.Save();
        }

        public void Register(IScope scope) => scope.Register<ILeaderboardService>(this);
        public void Unregister(IScope scope) => scope.Unregister<ILeaderboardService>();
    }
}
