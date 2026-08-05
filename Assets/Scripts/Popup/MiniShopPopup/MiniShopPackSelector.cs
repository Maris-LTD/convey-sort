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
        /// <summary>Tổng số pack show lúc mở MiniShop (trước khi bấm More Offers).</summary>
        private const int MaxPacks = 5;

        /// <summary>Trong đó có bao nhiêu coin pack.</summary>
        private const int CoinPackCount = 2;

        [Inject] private readonly IIapService _iapService;

        public List<string> GetInitialPackIds(List<ShopItem> availablePacks)
        {
            var validPacks = availablePacks.Where(p => p.ValidateShow()).ToList();

            if (validPacks.Count == 0)
                return new List<string>();

            var coinPacks = validPacks.Where(p => p.BundleDetail.productId.Contains("coin")).ToList();

            // Chưa mua gì (hoặc pack mua cuối đã bị ẩn/không có trong shop) -> mốc giá 0,
            // "gần nhất" thành "rẻ nhất trước".
            var lastPurchasedId = GetLastPurchasedPackId();
            var lastPurchasedPack = validPacks.FirstOrDefault(p => p.Id == lastPurchasedId);
            float lastPrice = lastPurchasedPack?.BundleDetail.price ?? 0f;

            var result = coinPacks
                .OrderBy(p => Mathf.Abs(p.BundleDetail.price - lastPrice))
                .Take(CoinPackCount)
                .Select(p => p.Id)
                .ToList();

            // Fill phần còn lại cho đủ MaxPacks (exclude coin pack đã add).
            result.AddRange(validPacks
                .Where(p => !result.Contains(p.Id))
                .OrderBy(p => Mathf.Abs(p.BundleDetail.price - lastPrice))
                .Take(MaxPacks - result.Count)
                .Select(p => p.Id));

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
