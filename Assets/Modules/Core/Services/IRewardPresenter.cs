using System;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Core.Services
{
    public interface IRewardPresenter
    {
        bool IsShowingRewards { get; }
        bool IsShowingChestRewards { get; }
        void ShowRewards(string title, float titleSize, RewardData[] rewards, Action onHidden = null);
        void HideRewards();
        bool TryShowChestRewards(RectTransform source, RewardData[] rewards, int rank, Action onClaim);
        void HideChestRewards();
    }
}
