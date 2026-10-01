using System.Collections.Generic;
using System.Linq;
using UnityEngine.Purchasing;

namespace Games.Modules.Iap.UnityPurchasing
{
    internal static class UnityIapOrders
    {
        public static Product FirstProduct(Order order)
        {
            return order?.CartOrdered?.Items()?.FirstOrDefault()?.Product;
        }

        public static IapOrder ToIapOrder(PendingOrder order, Product product)
        {
            ProductMetadata meta = product.metadata;
            return new IapOrder(
                product.definition.id,
                order.Info?.TransactionID,
                order.Info?.Receipt,
                meta != null ? meta.localizedPrice : 0m,
                meta?.isoCurrencyCode,
                product.definition.type == ProductType.NonConsumable,
                order);
        }

        public static List<IapOwnedProduct> ToOwned(Orders orders)
        {
            var owned = new List<IapOwnedProduct>();
            if (orders == null)
                return owned;

            Append(owned, orders.ConfirmedOrders);
            Append(owned, orders.PendingOrders);
            return owned;
        }

        public static IapFailReason MapFailReason(PurchaseFailureReason reason)
        {
            switch (reason)
            {
                case PurchaseFailureReason.UserCancelled:
                    return IapFailReason.UserCancelled;
                case PurchaseFailureReason.PaymentDeclined:
                    return IapFailReason.PaymentDeclined;

                // Store báo đã có giao dịch thành công cho đúng product này.
                case PurchaseFailureReason.DuplicateTransaction:
                    return IapFailReason.AlreadyOwned;

                case PurchaseFailureReason.PurchasingUnavailable:
                case PurchaseFailureReason.ProductUnavailable:
                case PurchaseFailureReason.StoreNotConnected:
                    return IapFailReason.StoreUnavailable;

                // ExistingPurchasePending / SignatureInvalid / ValidationFailure / PurchaseMissing:
                default:
                    return IapFailReason.Unknown;
            }
        }

        private static void Append<T>(List<IapOwnedProduct> owned, IEnumerable<T> orders) where T : Order
        {
            if (orders == null)
                return;

            foreach (T order in orders)
                owned.Add(new IapOwnedProduct(ResolveProductId(order), order?.Info?.Receipt));
        }

        private static string ResolveProductId(Order order)
        {
            Product product = FirstProduct(order);
            if (product != null)
                return product.definition.id;

            var info = order?.Info?.PurchasedProductInfo;
            return info != null && info.Count > 0 ? info[0].productId : null;
        }
    }
}
