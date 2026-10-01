using System;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Chest
{
    public class ChestClaimPresenter
    {
        [Inject] private readonly IRewardPresenter _rewardPresenter;

        public UniTask ClaimAsync(bool useSpinePopup, RectTransform sourceVisual, RewardData[] rewards,
            int rank, string defaultTitle, Action onGranted)
        {
            if (rewards == null || rewards.Length == 0)
            {
                onGranted?.Invoke();
                return UniTask.CompletedTask;
            }

            return useSpinePopup
                ? ShowWeeklyPopupAsync(sourceVisual, rewards, rank, onGranted)
                : ShowDefaultPopupAsync(rewards, defaultTitle, onGranted);
        }

        private async UniTask ShowWeeklyPopupAsync(RectTransform sourceVisual, RewardData[] rewards, int rank, Action onGranted)
        {
            bool granted = false;

            void GrantOnce()
            {
                if (granted)
                    return;

                granted = true;
                onGranted?.Invoke();
            }

            if (_rewardPresenter == null || !_rewardPresenter.TryShowChestRewards(sourceVisual, rewards, rank, GrantOnce))
            {
                GrantOnce();
                return;
            }

            await UniTask.WaitUntil(() => !_rewardPresenter.IsShowingChestRewards);

            GrantOnce();
        }

        private async UniTask ShowDefaultPopupAsync(RewardData[] rewards, string title, Action onGranted)
        {
            if (_rewardPresenter == null)
            {
                onGranted?.Invoke();
                return;
            }

            _rewardPresenter.ShowRewards(title, 100, rewards);

            await UniTask.WaitUntil(() => !_rewardPresenter.IsShowingRewards);

            onGranted?.Invoke();
        }
    }
}
