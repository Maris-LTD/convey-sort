using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Helper mỏng cho các event IAP mà nơi bắn KHÔNG có sẵn IapTransaction — cụ thể là
    /// <c>iap_offer_shown</c> (gói được hiển thị cho người chơi). Cần cho metric Conversion Rate
    /// (mua / nhìn thấy gói). Purchase/PurchaseFailed vẫn bắn trực tiếp trong IAPManager.
    /// </summary>
    public static class GameIapAnalytics
    {
        public static void OfferShown(string productId, string where)
        {
            if (string.IsNullOrEmpty(productId)) return;
            AnalyticsDebug.Log($"iap_offer_shown product={productId} where={where}");
            LiveOpsAnalytics.Iap.OfferShown(productId, ProductType.Consumable, where);
        }
    }
}
