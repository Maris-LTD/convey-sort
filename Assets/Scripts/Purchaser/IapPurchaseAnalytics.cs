using Games.Modules.Iap;
using LiveOpsSdk = VCGames.LiveOps.Analytics;

namespace MNV
{
    public static class IapPurchaseAnalytics
    {
        public static void Purchase(string where, IapOrder order)
        {
            // Dùng giá THẬT từ store (micros tiền tệ bản địa) + TransactionID store, KHÔNG dùng
            // bundle.price nội bộ. SDK tự dedup theo transaction_id + set purchase_number.
            BallSort.Analytics.AnalyticsDebug.Log(
                $"iap_purchase product={order.ProductId} price={order.LocalizedPrice} {order.Currency} " +
                $"txn={order.TransactionId}");

            LiveOpsSdk.LiveOpsAnalytics.Iap.Purchase(new LiveOpsSdk.IapTransaction
            {
                TransactionId = order.TransactionId,
                ProductId = order.ProductId,
                ProductType = order.NonConsumable
                    ? LiveOpsSdk.ProductType.NonConsumable
                    : LiveOpsSdk.ProductType.Consumable,
                PriceLocalMicros = LiveOpsSdk.IapAnalytics.Micros(order.LocalizedPrice),
                CurrencyLocal = order.Currency,
                Quantity = 1,
                Where = where,
            });

            BallSort.Analytics.Amore.AmoreIapAdapter.Purchased(where, order.ProductId,
                (float)order.LocalizedPrice,
                order.Currency ?? "USD");
        }

        public static void Failed(string where, IapFailure failure)
        {
            var failReason = MapFailReason(failure.Reason);

            BallSort.Analytics.AnalyticsDebug.Log(
                $"iap_purchase_failed product={failure.ProductId} reason={failReason} (unity={failure.BackendReason})");
            LiveOpsSdk.LiveOpsAnalytics.Iap.PurchaseFailed(failure.ProductId, where, failReason);
        }

        private static string MapFailReason(IapFailReason reason)
        {
            switch (reason)
            {
                case IapFailReason.UserCancelled:
                    return LiveOpsSdk.IapFailReason.UserCancel;
                case IapFailReason.PaymentDeclined:
                    return LiveOpsSdk.IapFailReason.PaymentDeclined;
                case IapFailReason.AlreadyOwned:
                    return LiveOpsSdk.IapFailReason.AlreadyOwned;
                case IapFailReason.StoreUnavailable:
                    return LiveOpsSdk.IapFailReason.StoreUnavailable;
                default:
                    return LiveOpsSdk.IapFailReason.Unknown;
            }
        }
    }
}
