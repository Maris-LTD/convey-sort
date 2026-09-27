using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.BattlePass.Tests
{
    public sealed class FakeIapStore : IIapStore
    {
        public readonly List<string> Purchases = new();
        public string Price { get; set; } = "$4.99";

        public event Action PricesUpdated
        {
            add { }
            remove { }
        }

        public bool TryGetPack(string productId, out IapPackInfo pack)
        {
            pack = default;
            return false;
        }

        public bool TryGetLocalizedPrice(string productId, out string price)
        {
            price = Price;
            return Price != null;
        }

        public void Purchase(string productId, PurchaseWhere where, Action onPurchased)
        {
            Purchases.Add(productId);
            onPurchased?.Invoke();
        }

        public void ReportOfferShown(string productId, PurchaseWhere where)
        {
        }
    }
}
