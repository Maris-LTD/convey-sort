using System;
using System.Collections.Generic;
using System.Linq;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Shop
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV", sourceAssembly: "Assembly-CSharp")]
    public class LoseShopPackSelector : IMiniShopPackProvider
    {
        private const int MaxPacks = 3;

        [Inject] private readonly IGamePurchaseHistory _history;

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
                .Where(p => !ordered.Contains(p) && p.Pack.price - lastPrice >= 0)
                .OrderBy(p => p.Pack.price - lastPrice));
            
            return ordered
                .Select(p => p.Id)
                .Distinct()
                .Take(MaxPacks)
                .ToList();
        }

        private float GetLastPurchasedPrice(List<ShopItem> valid)
        {
            return _history.TryGetLastPurchase(out _, out float price) ? price : 0f;
        }
    }
}
