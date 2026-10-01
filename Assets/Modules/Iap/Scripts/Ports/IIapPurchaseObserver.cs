using Games.Core.Economy;

namespace Games.Modules.Iap
{
    public interface IIapPurchaseObserver
    {
        void OfferShown(string productId, bool oneTime, PurchaseWhere where);
        void Purchased(IapOrder order, PurchaseWhere where);
        void PurchaseConfirmed(IapOrder order);
        void PurchaseFailed(IapFailure failure, PurchaseWhere where);
    }
}
