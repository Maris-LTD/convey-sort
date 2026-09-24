using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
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
            IIapStore store = Eject.GetService<IIapStore>();
            return store != null && store.TryGetPack(productId, out IapPackInfo pack) && pack.OneTime
                ? ProductType.NonConsumable
                : ProductType.Consumable;
        }
    }
}
