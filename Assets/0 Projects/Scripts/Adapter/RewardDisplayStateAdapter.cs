using Games.Core.Services;
using MNV;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class RewardDisplayStateAdapter : IRewardDisplayState
    {
        public bool IsBusy =>
            (PopupManager.Instance != null && PopupManager.Instance.IsShowing<RewardPopup>())
            || RewardClaimFlyRunner.IsPlaying;
    }
}
