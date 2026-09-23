using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using UnityEngine;

namespace MNV
{
    public class WeeklyRewardClaimer : MonoBehaviour
    {
        [SerializeField] private LoopLeaderboard loopLeaderboard;
        [SerializeField] private string fallbackTitle = "Season Rewards!";

        [Inject] private readonly ILeaderboardService leaderboard;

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

            ChestUI chest = FindChest(rank);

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

        private ChestUI FindChest(int rank)
        {
            if (loopLeaderboard == null)
                return null;

            ChestUI chest = loopLeaderboard.GetMyChest();
            return chest != null ? chest : loopLeaderboard.GetChestForRank(rank);
        }

        private async UniTask ShowFallbackAsync(RewardData[] rewards)
        {
            PopupManager.Instance.Show<RewardPopup>().Setup(fallbackTitle, 100, rewards);
            await UniTask.WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
        }
    }
}
