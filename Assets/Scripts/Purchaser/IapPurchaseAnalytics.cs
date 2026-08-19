using System.Linq;
using UnityEngine.Purchasing;
using LiveOpsSdk = VCGames.LiveOps.Analytics;

namespace MNV
{
    public static class IapPurchaseAnalytics
    {
        public static void Purchase(string productId, string where, Order order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            var meta = product?.metadata;

            // Dùng giá THẬT từ store (micros tiền tệ bản địa) + TransactionID store, KHÔNG dùng
            // bundle.price nội bộ. SDK tự dedup theo transaction_id + set purchase_number.
            BallSort.Analytics.AnalyticsDebug.Log(
                $"iap_purchase product={productId} price={meta?.localizedPrice} {meta?.isoCurrencyCode} " +
                $"txn={order.Info?.TransactionID}");

            LiveOpsSdk.LiveOpsAnalytics.Iap.Purchase(new LiveOpsSdk.IapTransaction
            {
                TransactionId = order.Info?.TransactionID,
                ProductId = productId,
                ProductType = product != null && product.definition.type == ProductType.NonConsumable
                    ? LiveOpsSdk.ProductType.NonConsumable
                    : LiveOpsSdk.ProductType.Consumable,
                PriceLocalMicros = meta != null ? LiveOpsSdk.IapAnalytics.Micros(meta.localizedPrice) : 0,
                CurrencyLocal = meta?.isoCurrencyCode,
                Quantity = 1,
                Where = where,
            });

            BallSort.Analytics.Amore.AmoreIapAdapter.Purchased(where, productId,
                meta != null ? (float)meta.localizedPrice : 0f,
                meta?.isoCurrencyCode ?? "USD");
        }

        public static void Failed(string productId, string where, PurchaseFailureReason reason)
        {
            var failReason = MapFailReason(reason);

            BallSort.Analytics.AnalyticsDebug.Log(
                $"iap_purchase_failed product={productId} reason={failReason} (unity={reason})");
            LiveOpsSdk.LiveOpsAnalytics.Iap.PurchaseFailed(productId, where, failReason);
        }

        private static string MapFailReason(PurchaseFailureReason reason)
        {
            switch (reason)
            {
                case PurchaseFailureReason.UserCancelled:
                    return LiveOpsSdk.IapFailReason.UserCancel;
                case PurchaseFailureReason.PaymentDeclined:
                    return LiveOpsSdk.IapFailReason.PaymentDeclined;

                // Store báo đã có giao dịch thành công cho đúng product này.
                case PurchaseFailureReason.DuplicateTransaction:
                    return LiveOpsSdk.IapFailReason.AlreadyOwned;

                case PurchaseFailureReason.PurchasingUnavailable:
                case PurchaseFailureReason.ProductUnavailable:
                case PurchaseFailureReason.StoreNotConnected:
                    return LiveOpsSdk.IapFailReason.StoreUnavailable;

                // ExistingPurchasePending / SignatureInvalid / ValidationFailure / PurchaseMissing:
                default:
                    return LiveOpsSdk.IapFailReason.Unknown;
            }
        }
    }
}
