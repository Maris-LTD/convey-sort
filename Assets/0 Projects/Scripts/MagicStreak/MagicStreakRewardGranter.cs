using System.Collections.Generic;
using BallSort.Gameplay;
using MNV;

namespace BallSort.MagicStreak
{
    public static class MagicStreakRewardGranter
    {
        public static void GrantAll(IEnumerable<RewardData> rewards)
        {
            foreach (var reward in rewards)
                Grant(reward);

            UserData.CallALlEvent();
        }

        // ItemType.Live trong module này tính theo PHÚT (khớp text hiển thị m/h ở
        // UIRewardMagicStreak + RewardPopup), nên KHÔNG nhân 60 như MNV.RewardGranter
        // (đang phục vụ Leaderboard với đơn vị giờ).
        private static void Grant(RewardData reward)
        {
            switch (reward.itemType)
            {
                case ItemType.Coin:
                    UserData.AddCoin(reward.amount, isEventCallLater: true);
                    break;

                case ItemType.Live:
                    UserData.SetUnlimitedLife(reward.amount);
                    break;

                case ItemType.Booster1:
                    UserData.AddQuantity(BoosterType.Undo, reward.amount);
                    break;

                case ItemType.Booster2:
                    UserData.AddQuantity(BoosterType.Shuffle, reward.amount);
                    break;

                case ItemType.Booster3:
                    UserData.AddQuantity(BoosterType.AddSlot, reward.amount);
                    break;

                case ItemType.Booster4:
                    UserData.AddQuantity(BoosterType.RemoveColor, reward.amount);
                    break;
            }
        }
    }
}
