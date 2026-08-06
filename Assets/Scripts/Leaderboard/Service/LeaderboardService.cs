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
            // Đọc TRƯỚC ClearPending: còn mùa đã kết thúc đang treo = đây là lượt nhận thưởng thật.
            // LeaderboardPage.PlayRewardAsync có nhánh finally gọi bù, lượt gọi thứ hai thấy
            // pending = 0 nên không bắn complete lần nữa.
            var data = UserData.Data;
            bool hadPendingSeason = data != null && data.lastEndedSeasonId != 0;

            if (rewards != null)
                RewardGranter.GrantAll(rewards, VCGames.LiveOps.Analytics.Game.Source.Leaderboard);

            ClearPending();

            // Choke point duy nhất của cả 3 call site (WeeklyRewardClaimer + 2 nhánh của
            // LeaderboardPage.PlayRewardAsync) -> bắn ở đây thì không thiếu ở nhánh fallback.
            // Thưởng KHÔNG log ở đây: nó đi bằng resource_earn(source=leaderboard) trong RewardGranter.
            if (hadPendingSeason && rewards != null && rewards.Length > 0)
                BallSort.Analytics.GameFunnelAnalytics.EventComplete(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.WeeklyReward);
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
            var data = UserData.Data;
            if (data == null || data.lastEndedSeasonId == 0)
                return LoadBoardAsync();

            SeasonInfo ended = provider.GetSeasonById(data.lastEndedSeasonId);
            return repository.LoadAsync(ended, data.lastEndedScore);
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
