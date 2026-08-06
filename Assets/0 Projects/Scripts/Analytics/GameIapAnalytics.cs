using BallSort.OutGame;
using Electron.Eject;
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
            var productType = ResolveProductType(productId);
            AnalyticsDebug.Log($"iap_offer_shown product={productId} type={productType} where={where}");
            LiveOpsAnalytics.Iap.OfferShown(productId, productType, where);
        }

        /// <summary>
        /// Phải khớp product type mà IAPManager register cho store (cờ oneTime của config SHOP),
        /// không thì cùng một SKU ra 'consumable' ở offer_shown và 'non_consumable' ở purchase —
        /// Conversion Rate cắt theo product_type sẽ không nối được mẫu số với tử số.
        /// </summary>
        private static string ResolveProductType(string productId)
        {
            // Eject trả default (null) khi service chưa register -> chỉ fallback, không nổ.
            var bundle = Eject.GetService<IIapService>()?.GetBundle(productId);
            return bundle != null && bundle.oneTime
                ? ProductType.NonConsumable
                : ProductType.Consumable;
        }
    }
}
