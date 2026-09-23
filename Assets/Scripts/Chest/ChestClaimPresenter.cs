using System;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV.Weekly;
using UnityEngine;

namespace MNV
{
    public class ChestClaimPresenter
    {
        [Inject] private readonly IGamePopup _gamePopup;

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

            WeeklyRewardPopup popup = _gamePopup?.Get<WeeklyRewardPopup>();
            if (popup == null)
            {
                GrantOnce();
                return;
            }

            popup.Setup(sourceVisual, rewards, rank, GrantOnce);
            _gamePopup.Show<WeeklyRewardPopup>();

            await UniTask.WaitUntil(() => !_gamePopup.IsShowing<WeeklyRewardPopup>());

            GrantOnce();
        }

        private async UniTask ShowDefaultPopupAsync(RewardData[] rewards, string title, Action onGranted)
        {
            if (_gamePopup == null)
            {
                onGranted?.Invoke();
                return;
            }

            _gamePopup.Show<RewardPopup>().Setup(title, 100, rewards);

            await UniTask.WaitUntil(() => !_gamePopup.IsShowing<RewardPopup>());

            onGranted?.Invoke();
        }
    }
}
