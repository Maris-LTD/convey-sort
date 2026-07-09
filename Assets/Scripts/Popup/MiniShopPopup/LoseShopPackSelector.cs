using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MNV
{
    [Serializable]
    public class LoseShopPackSelector : IMiniShopPackProvider
    {
        private const int MaxPacks = 3;

        // Thứ tự recommend: Revive -> OneTime -> pack có giá gần lần mua cuối nhất.
        // Điều kiện "mua rồi thì ẩn" đã nằm trong ShopItem.ValidateShow() (qua IPackBehaviour).
        public List<string> GetInitialPackIds(List<ShopItem> availablePacks)
        {
            var valid = availablePacks.Where(p => p.ValidateShow()).ToList();
            if (valid.Count == 0)
                return new List<string>();

            var ordered = new List<ShopItem>();
            ordered.AddRange(valid.Where(p => p.Category == PackCategory.Revive));
            ordered.AddRange(valid.Where(p => p.Category == PackCategory.OneTime));

            float lastPrice = GetLastPurchasedPrice(valid);
            ordered.AddRange(valid
                .Where(p => !ordered.Contains(p))
                .OrderBy(p => Mathf.Abs(p.BundleDetail.price - lastPrice)));

            return ordered
                .Select(p => p.Id)
                .Distinct()
                .Take(MaxPacks)
                .ToList();
        }

        private float GetLastPurchasedPrice(List<ShopItem> valid)
        {
            var lastId = UserData.Data.productBuyeds?
                .OrderByDescending(p => p.date)
                .FirstOrDefault()?
                .productId;

            return valid.FirstOrDefault(p => p.Id == lastId)?.BundleDetail.price ?? 0f;
        }
    }
}
