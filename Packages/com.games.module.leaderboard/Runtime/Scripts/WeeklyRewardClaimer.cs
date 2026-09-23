using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public class WeeklyRewardClaimer : MonoBehaviour
    {
        [SerializeField] private LoopLeaderboard loopLeaderboard;
        [SerializeField] private string fallbackTitle = "Season Rewards!";

        [Inject] private readonly ILeaderboardService leaderboard;
        [Inject] private readonly IRewardPresenter _rewardPresenter;

        private ILeaderboardService Leaderboard =>
            leaderboard ?? Eject.GetService<ILeaderboardService>();

        public async UniTask ClaimWeeklyRewardAsync(SeasonIntro intro)
        {
            if (intro == null || !intro.HasReward)
                return;

            RewardData[] rewards = intro.Rewards;
            if (rewards == null || rewards.Length == 0)
                return;

            int rank = intro.RewardRank;

            bool granted = false;

            void GrantOnce()
            {
                if (granted)
                    return;

                granted = true;
                Leaderboard?.ClaimSeasonReward(rewards);
            }

            IChestVisual chest = FindChest(rank);

            try
            {
                if (chest != null)
                    await chest.ClaimAsync(rewards, rank, GrantOnce);
                else
                    await ShowFallbackAsync(rewards);
            }
            finally
            {
                GrantOnce();
            }
        }

        private IChestVisual FindChest(int rank)
        {
            if (loopLeaderboard == null)
                return null;

            var chest = loopLeaderboard.GetMyChest();
            if (chest == null)
                chest = loopLeaderboard.GetChestForRank(rank);

            return chest != null ? chest : null;
        }

        private async UniTask ShowFallbackAsync(RewardData[] rewards)
        {
            _rewardPresenter.ShowRewards(fallbackTitle, 100, rewards);
            await UniTask.WaitUntil(() => !_rewardPresenter.IsShowingRewards);
        }
    }
}
