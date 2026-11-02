using Games.Core.Economy;
using Iap = Games.Modules.Iap;

namespace BallSort.Analytics
{
    public static class GameIapAnalytics
    {
        public static void OfferShown(string productId, string where)
        {
            AnalyticsDebug.Log($"iap_offer_shown product={productId} where={where}");
        }

        public static void Purchase(string where, Iap.IapOrder order)
        {
            AnalyticsDebug.Log($"iap_purchase product={order.ProductId} where={where}");
        }

        public static void Failed(string where, Iap.IapFailure failure)
        {
            AnalyticsDebug.Log($"iap_purchase_failed product={failure.ProductId} where={where}");
        }
    }
}
