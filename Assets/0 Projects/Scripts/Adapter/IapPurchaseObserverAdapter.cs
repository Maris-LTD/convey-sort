using BallSort.Analytics;
using Games.Core.Economy;
using Games.Modules.Iap;

namespace BallSort
{
    public class IapPurchaseObserverAdapter : IIapPurchaseObserver
    {
        public void OfferShown(string productId, bool oneTime, PurchaseWhere where)
        {
            GameIapAnalytics.OfferShown(productId, where.ToEventValue());
        }

        public void Purchased(IapOrder order, PurchaseWhere where)
        {
            GameIapAnalytics.Purchase(where.ToEventValue(), order);
        }

        public void PurchaseConfirmed(IapOrder order)
        {
        }

        public void PurchaseFailed(IapFailure failure, PurchaseWhere where)
        {
            GameIapAnalytics.Failed(where.ToEventValue(), failure);
        }
    }
}
