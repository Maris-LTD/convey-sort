using System;
using Cysharp.Threading.Tasks;
using Games.Core.Economy;
using MNV.Weekly;
using UnityEngine;

namespace MNV
{
    public class ChestClaimPresenter
    {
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

            WeeklyRewardPopup popup = PopupManager.Instance.Get<WeeklyRewardPopup>();
            popup.Setup(sourceVisual, rewards, rank, GrantOnce);
            PopupManager.Instance.Show<WeeklyRewardPopup>();

            await UniTask.WaitUntil(() => !PopupManager.Instance.IsShowing<WeeklyRewardPopup>());

            GrantOnce();
        }

        private async UniTask ShowDefaultPopupAsync(RewardData[] rewards, string title, Action onGranted)
        {
            PopupManager.Instance.Show<RewardPopup>().Setup(title, 100, rewards);

            await UniTask.WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());

            onGranted?.Invoke();
        }
    }
}
