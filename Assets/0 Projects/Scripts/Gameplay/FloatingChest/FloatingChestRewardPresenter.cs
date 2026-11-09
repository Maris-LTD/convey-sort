using Games.Core.Economy;
using Games.Core.Services;
using Games.Modules.GameFlow;

namespace BallSort.Gameplay.FloatingChest
{
    public static class FloatingChestRewardPresenter
    {
        public static void ShowReward(FloatingChestReward reward, IGamePopup popupService)
        {
            ItemType itemType = reward.type switch
            {
                FloatingChestRewardType.Coin => ItemType.Coin,
                FloatingChestRewardType.AddSlot => ItemType.Booster3,
                FloatingChestRewardType.RemoveColor => ItemType.Booster4,
                FloatingChestRewardType.Live => ItemType.Live,
                _ => ItemType.Coin
            };

            var rewardData = new RewardData(itemType, reward.amount);
            if (popupService != null)
            {
                var popup = popupService.Get<RewardPopup>();
                if (popup != null)
                {
                    popup.Setup("Rương May Mắn", 100, rewardData);
                    popupService.Show<RewardPopup>();
                }
                return;
            }

            if (PopupManager.Instance != null)
            {
                var popup = PopupManager.Instance.Get<RewardPopup>();
                if (popup != null)
                {
                    popup.Setup("Rương May Mắn", 100, rewardData);
                    PopupManager.Instance.Show<RewardPopup>();
                }
            }
        }
    }
}
