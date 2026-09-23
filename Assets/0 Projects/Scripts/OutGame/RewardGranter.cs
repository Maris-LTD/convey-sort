using System.Collections.Generic;
using BallSort;
using BallSort.Analytics;
using BallSort.Gameplay;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using VCGames.LiveOps.Analytics.Game;

namespace MNV
{
    public static class RewardGranter
    {
        // source = hằng Source.* (registry): iap / daily_bonus / leaderboard / rewarded_ad /
        // level_win / liveops_event. Truyền để analytics phân tách nguồn coin/booster.
        // addToCache = true khi sau đó có màn reward fly: coin cộng vào data ngay nhưng bị giữ khỏi
        // DisplayCoin, còn booster/life thì HOÃN cộng — cả hai chỉ hiện ra khi item bay tới đích
        // (RewardClaimFlyRunner gọi ReleaseCache/FlushPending).
        // Chỉ bật khi chắc chắn có fly, không thì cache không ai nhả và UI hụt quà.
        public static void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
        {
            foreach (var reward in rewards)
                Grant(reward, source, addToCache);
        }

        private static void Grant(RewardData reward, string source, bool addToCache)
        {
            switch (reward.itemType)
            {
                // Entitlement remove_ads suy từ danh sách boughtProduct (GameUserData.IsRemoveAdsPurchased),
                // không có state riêng để set — ở đây chỉ ghi nhận vào economy cho đúng dòng tài nguyên.
                case ItemType.RemoveAds:
                    GameEconomyAnalytics.Earn(ResourceType.RemoveAds, 1, source);
                    break;
                case ItemType.Coin:
                    AddCoin(reward.amount, source, addToCache);
                    break;
                case ItemType.Live:
                    AddUnlimitedLife(reward.amount, addToCache);
                    break;
                case ItemType.Booster1:
                    AddBooster(BoosterType.Undo, reward.amount, source, addToCache);
                    break;
                case ItemType.Booster2:
                    AddBooster(BoosterType.Shuffle, reward.amount, source, addToCache);
                    break;
                case ItemType.Booster3:
                    AddBooster(BoosterType.AddSlot, reward.amount, source, addToCache);
                    break;
                case ItemType.Booster4:
                    AddBooster(BoosterType.RemoveColor, reward.amount, source, addToCache);
                    break;
            }
        }

        // Scene gameplay/bootstrap có thể chưa register GameUserData → fallback thẳng UserData
        // để không nuốt quà, đổi lại lần đó không có cache.
        private static void AddCoin(int amount, string source, bool addToCache)
        {
            IGameCoinData coinData = Eject.GetService<IGameCoinData>();
            if (coinData == null)
            {
                UserData.AddCoin(amount, true, source: source);
                return;
            }

            coinData.AddCoin(amount, isEventCallLater: true, addToCache: addToCache, source: source);
        }

        private static void AddBooster(BoosterType boosterType, int amount, string source, bool addToCache)
        {
            IBallSortBoosterData boosterData = Eject.GetService<IBallSortBoosterData>();
            if (boosterData == null)
            {
                UserData.AddQuantity(boosterType, amount, source);
                return;
            }

            boosterData.AddQuantity(boosterType, amount, source, addToCache);
        }

        private static void AddUnlimitedLife(int minutes, bool addToCache)
        {
            IGameLiveData liveData = Eject.GetService<IGameLiveData>();
            if (liveData == null)
            {
                UserData.SetUnlimitedLife(minutes);
                return;
            }

            liveData.SetUnlimitedLife(minutes, addToCache);
        }
    }
}
