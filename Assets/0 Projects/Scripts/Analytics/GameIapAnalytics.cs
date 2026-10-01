using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using VCGames.LiveOps.Analytics;
using Iap = Games.Modules.Iap;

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

        public static void Purchase(string where, Iap.IapOrder order)
        {
            // Dùng giá THẬT từ store (micros tiền tệ bản địa) + TransactionID store, KHÔNG dùng
            // bundle.price nội bộ. SDK tự dedup theo transaction_id + set purchase_number.
            AnalyticsDebug.Log(
                $"iap_purchase product={order.ProductId} price={order.LocalizedPrice} {order.Currency} " +
                $"txn={order.TransactionId}");

            LiveOpsAnalytics.Iap.Purchase(new IapTransaction
            {
                TransactionId = order.TransactionId,
                ProductId = order.ProductId,
                ProductType = order.NonConsumable ? ProductType.NonConsumable : ProductType.Consumable,
                PriceLocalMicros = IapAnalytics.Micros(order.LocalizedPrice),
                CurrencyLocal = order.Currency,
                Quantity = 1,
                Where = where,
            });

            Amore.AmoreIapAdapter.Purchased(where, order.ProductId, (float)order.LocalizedPrice,
                order.Currency ?? "USD");
        }

        public static void Failed(string where, Iap.IapFailure failure)
        {
            var failReason = MapFailReason(failure.Reason);

            AnalyticsDebug.Log(
                $"iap_purchase_failed product={failure.ProductId} reason={failReason} (unity={failure.BackendReason})");
            LiveOpsAnalytics.Iap.PurchaseFailed(failure.ProductId, where, failReason);
        }

        private static string MapFailReason(Iap.IapFailReason reason)
        {
            switch (reason)
            {
                case Iap.IapFailReason.UserCancelled:
                    return IapFailReason.UserCancel;
                case Iap.IapFailReason.PaymentDeclined:
                    return IapFailReason.PaymentDeclined;
                case Iap.IapFailReason.AlreadyOwned:
                    return IapFailReason.AlreadyOwned;
                case Iap.IapFailReason.StoreUnavailable:
                    return IapFailReason.StoreUnavailable;
                default:
                    return IapFailReason.Unknown;
            }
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
