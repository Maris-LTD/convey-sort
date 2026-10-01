using System;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;
using UnityEngine;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class RewardPresenterAdapter : IRewardPresenter
    {
        [Inject] private readonly IGamePopup _gamePopup;

        public bool IsShowingRewards => _gamePopup.IsShowing<RewardPopup>();

        public bool IsShowingChestRewards => _gamePopup.IsShowing<WeeklyRewardPopup>();

        public void ShowRewards(string title, float titleSize, RewardData[] rewards, Action onHidden = null)
        {
            RewardPopup popup = _gamePopup.Show<RewardPopup>();
            popup.Setup(title, titleSize, rewards);
            if (onHidden != null)
                popup.SetOnHideComplete(onHidden);
        }

        public void HideRewards()
        {
            if (IsShowingRewards)
                _gamePopup.Hide<RewardPopup>();
        }

        public bool TryShowChestRewards(RectTransform source, RewardData[] rewards, int rank, Action onClaim)
        {
            WeeklyRewardPopup popup = _gamePopup.Get<WeeklyRewardPopup>();
            if (popup == null)
                return false;

            popup.Setup(source, rewards, rank, onClaim);
            _gamePopup.Show<WeeklyRewardPopup>();
            return true;
        }

        public void HideChestRewards()
        {
            if (IsShowingChestRewards)
                _gamePopup.Hide<WeeklyRewardPopup>();
        }
    }
}
