using BallSort.OutGame;
using Electron.Eject;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    public static class GameIapAnalytics
    {
        public static void OfferShown(string productId, string where)
        {
            if (string.IsNullOrEmpty(productId)) return;
            var productType = ResolveProductType(productId);
            AnalyticsDebug.Log($"iap_offer_shown product={productId} type={productType} where={where}");
            LiveOpsAnalytics.Iap.OfferShown(productId, productType, where);
            Amore.AmoreIapAdapter.OfferShown(where, productId);
        }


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
