using BallSort.Analytics;
using Games.Core.Economy;
using Games.Modules.Iap;
using MNV;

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
            IapPurchaseAnalytics.Purchase(where.ToEventValue(), order);
        }

        public void PurchaseConfirmed(IapOrder order)
        {
            IapVerificationReporter.Report(order.ProductId, order.TransactionId, (double)order.LocalizedPrice,
                order.Currency);
        }

        public void PurchaseFailed(IapFailure failure, PurchaseWhere where)
        {
            IapPurchaseAnalytics.Failed(where.ToEventValue(), failure);
        }
    }
}
