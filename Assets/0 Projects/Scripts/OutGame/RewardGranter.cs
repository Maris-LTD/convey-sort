using System.Collections.Generic;
using BallSort.Analytics;
using BallSort.Gameplay;
using VCGames.LiveOps.Analytics.Game;

namespace MNV
{
    public static class RewardGranter
    {
        // source = hằng Source.* (registry): iap / daily_bonus / leaderboard / rewarded_ad /
        // level_win / liveops_event. Truyền để analytics phân tách nguồn coin/booster.
        public static void GrantAll(IEnumerable<RewardData> rewards, string source)
        {
            foreach (var reward in rewards)
                Grant(reward, source);
        }

        private static void Grant(RewardData reward, string source)
        {
            switch (reward.itemType)
            {
                // Entitlement remove_ads suy từ danh sách boughtProduct (GameUserData.IsRemoveAdsPurchased),
                // không có state riêng để set — ở đây chỉ ghi nhận vào economy cho đúng dòng tài nguyên.
                case ItemType.RemoveAds:
                    GameEconomyAnalytics.Earn(ResourceType.RemoveAds, 1, source);
                    break;
                case ItemType.Coin:
                    UserData.AddCoin(reward.amount, true);
                    GameEconomyAnalytics.Earn(ResourceType.Coin, reward.amount, source);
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
