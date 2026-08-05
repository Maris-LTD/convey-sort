using System.Collections.Generic;
using BallSort.Analytics;
using BallSort.Gameplay;
using MNV;
using LoaGame = VCGames.LiveOps.Analytics.Game;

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
            // Magic streak có Source riêng trong registry. Earn SAU khi grant để balance_after đúng.
            const string source = LoaGame.Source.MagicStreak;
            switch (reward.itemType)
            {
                case ItemType.Coin:
                    UserData.AddCoin(reward.amount, isEventCallLater: true);
                    GameEconomyAnalytics.Earn(LoaGame.ResourceType.Coin, reward.amount, source);
                    break;

                case ItemType.Live:
                    UserData.SetUnlimitedLife(reward.amount);
                    break;

                case ItemType.Booster1:
                    UserData.AddQuantity(BoosterType.Undo, reward.amount);
                    GameEconomyAnalytics.Earn(GameEconomyAnalytics.BoosterResource(BoosterType.Undo), reward.amount, source);
                    break;

                case ItemType.Booster2:
                    UserData.AddQuantity(BoosterType.Shuffle, reward.amount);
                    GameEconomyAnalytics.Earn(GameEconomyAnalytics.BoosterResource(BoosterType.Shuffle), reward.amount, source);
                    break;

                case ItemType.Booster3:
                    UserData.AddQuantity(BoosterType.AddSlot, reward.amount);
                    GameEconomyAnalytics.Earn(GameEconomyAnalytics.BoosterResource(BoosterType.AddSlot), reward.amount, source);
                    break;

                case ItemType.Booster4:
                    UserData.AddQuantity(BoosterType.RemoveColor, reward.amount);
                    GameEconomyAnalytics.Earn(GameEconomyAnalytics.BoosterResource(BoosterType.RemoveColor), reward.amount, source);
                    break;
            }
        }
    }
}
