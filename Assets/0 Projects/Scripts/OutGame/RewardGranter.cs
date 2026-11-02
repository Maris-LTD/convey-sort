using System.Collections.Generic;
using BallSort;
using BallSort.Gameplay;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;

namespace MNV
{
    public static class RewardGranter
    {
        public static void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
        {
            foreach (var reward in rewards)
                Grant(reward, source, addToCache);
        }

        private static void Grant(RewardData reward, string source, bool addToCache)
        {
            switch (reward.itemType)
            {
                case ItemType.RemoveAds:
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

        private static void AddCoin(int amount, string source, bool addToCache)
        {
            Eject.GetService<IGameCoinData>()
                ?.AddCoin(amount, isEventCallLater: true, addToCache: addToCache, source: source);
        }

        private static void AddBooster(BoosterType boosterType, int amount, string source, bool addToCache)
        {
            Eject.GetService<IBallSortBoosterData>()?.AddQuantity(boosterType, amount, source, addToCache);
        }

        private static void AddUnlimitedLife(int minutes, bool addToCache)
        {
            Eject.GetService<IGameLiveData>()?.SetUnlimitedLife(minutes, addToCache);
        }
    }
}
