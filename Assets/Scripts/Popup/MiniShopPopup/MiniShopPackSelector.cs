using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.OutGame;
using Electron.Eject;
using UnityEngine;

namespace MNV
{
    [Serializable]
    public class MiniShopPackSelector : IMiniShopPackProvider
    {
        [Inject] private readonly IIapService _iapService;

        public List<string> GetInitialPackIds(List<ShopItem> availablePacks)
        {
            var validPacks = availablePacks.Where(p => p.ValidateShow()).ToList();

            if (validPacks.Count == 0)
                return new List<string>();

            var result = new List<string>();
            var lastPurchasedId = GetLastPurchasedPackId();
            var lastPurchasedPack = validPacks.FirstOrDefault(p => p.Id == lastPurchasedId);

            var coinPacks = validPacks.Where(p => p.BundleDetail.productId.Contains("coin")).ToList();

            if (lastPurchasedPack != null)
            {
                var lastPrice = lastPurchasedPack.BundleDetail.price;

                // Thêm coin pack có price gần nhất với last purchased
                if (coinPacks.Count > 0)
                {
                    var nearestCoinPack = coinPacks
                        .OrderBy(p => Mathf.Abs(p.BundleDetail.price - lastPrice))
                        .First();
                    result.Add(nearestCoinPack.Id);
                }

                // Thêm 3 pack khác gần nhất (exclude coin pack đã add)
                var nearestPacks = validPacks
                    .Where(p => !result.Contains(p.Id))
                    .OrderBy(p => Mathf.Abs(p.BundleDetail.price - lastPrice))
                    .Take(3)
                    .Select(p => p.Id)
                    .ToList();
                result.AddRange(nearestPacks);
            }
            else
            {
                // Nếu user chưa mua gì, thêm 1 coin pack đầu tiên
                if (coinPacks.Count > 0)
                {
                    result.Add(coinPacks.First().Id);
                }

                // Thêm 3 pack tiếp theo
                var remainingPacks = validPacks
                    .Where(p => !result.Contains(p.Id))
                    .Take(3)
                    .Select(p => p.Id)
                    .ToList();
                result.AddRange(remainingPacks);
            }

            return result;
        }

        private string GetLastPurchasedPackId()
        {
            var purchases = UserData.Data.productBuyeds;
            if (purchases == null || purchases.Count == 0)
                return null;

            return purchases
                .OrderByDescending(p => p.date)
                .FirstOrDefault()
                ?.productId;
        }
    }
}
