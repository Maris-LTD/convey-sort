using System;
using System.Collections.Generic;
using System.Linq;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Shop
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV", sourceAssembly: "Assembly-CSharp")]
    public class MiniShopPackSelector : IMiniShopPackProvider
    {
        /// <summary>Tổng số pack show lúc mở MiniShop (trước khi bấm More Offers).</summary>
        private const int MaxPacks = 5;

        /// <summary>Trong đó có bao nhiêu coin pack.</summary>
        private const int CoinPackCount = 2;

        [Inject] private readonly IGamePurchaseHistory _history;

        public List<string> GetInitialPackIds(List<ShopItem> availablePacks)
        {
            var validPacks = availablePacks.Where(p => p.ValidateShow()).ToList();

            if (validPacks.Count == 0)
                return new List<string>();

            var featuredIds = validPacks
                .Where(p => p.Category == PackCategory.Featured)
                .Take(MaxPacks)
                .Select(p => p.Id)
                .ToList();
            validPacks.RemoveAll(p => featuredIds.Contains(p.Id));

            var result = SelectByLastPurchase(validPacks, MaxPacks - featuredIds.Count);
            featuredIds.AddRange(result);
            return featuredIds;
        }

        private List<string> SelectByLastPurchase(List<ShopItem> validPacks, int maxPacks)
        {
            if (maxPacks <= 0 || validPacks.Count == 0)
                return new List<string>();

            var coinPacks = validPacks.Where(p => p.Pack.productId.Contains("coin")).ToList();

            // Chưa mua gì (hoặc pack mua cuối đã bị ẩn/không có trong shop) -> mốc giá 0,
            // "gần nhất" thành "rẻ nhất trước".
            var lastPurchasedId = GetLastPurchasedPackId();
            var lastPurchasedPack = validPacks.FirstOrDefault(p => p.Id == lastPurchasedId);
            float lastPrice = lastPurchasedPack?.Pack.price ?? 0f;

            var result = coinPacks
                .OrderBy(p => Mathf.Abs(p.Pack.price - lastPrice))
                .Take(Mathf.Min(CoinPackCount, maxPacks))
                .Select(p => p.Id)
                .ToList();

            // Fill phần còn lại cho đủ MaxPacks (exclude coin pack đã add).
            result.AddRange(validPacks
                .Where(p => !result.Contains(p.Id))
                .OrderBy(p => Mathf.Abs(p.Pack.price - lastPrice))
                .Take(maxPacks - result.Count)
                .Select(p => p.Id));

            return result;
        }

        private string GetLastPurchasedPackId()
        {
            return _history.TryGetLastPurchase(out string productId, out _) ? productId : null;
        }
    }
}
