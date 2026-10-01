using System;
using Games.Core.Economy;

namespace Games.Core.Services
{
    public interface IIapStore
    {
        event Action PricesUpdated;
        bool TryGetPack(string productId, out IapPackInfo pack);
        bool TryGetLocalizedPrice(string productId, out string price);
        void Purchase(string productId, PurchaseWhere where, Action onPurchased);
        void ReportOfferShown(string productId, PurchaseWhere where);
    }
}
