using System.Collections.Generic;
using System.Linq;
using BallSort.OutGame;
using Electron.Eject;
using UnityEngine.Purchasing;

namespace MNV
{
    public static class IapEntitlementRecorder
    {
        private const string SyntheticReceiptPrefix = "restored:";

        public static int RecordAll(Orders orders)
        {
            if (orders == null)
                return 0;

            return Record(orders.ConfirmedOrders) + Record(orders.PendingOrders);
        }

        public static bool HasAnyEntitlement()
        {
            var bundles = Eject.GetService<IIapService>()?.GetBundles();
            if (bundles == null)
                return false;

            for (var i = 0; i < bundles.Count; i++)
            {
                var bundle = bundles[i];
                if (bundle.oneTime && IsRecorded(bundle.productId))
                    return true;
            }

            return false;
        }

        private static int Record(IEnumerable<Order> orders)
        {
            if (orders == null)
                return 0;

            var recorded = 0;
            foreach (var order in orders)
            {
                if (Record(order))
                    recorded++;
            }

            return recorded;
        }

        private static bool Record(Order order)
        {
            var productId = ResolveProductId(order);
            if (string.IsNullOrEmpty(productId) || IsRecorded(productId))
                return false;

            var bundle = Eject.GetService<IIapService>()?.GetBundle(productId);
            if (bundle == null || !bundle.oneTime)
                return false;

            var data = UserData.Data;
            if (data == null)
                return false;

            data.productBuyeds ??= new List<ProductBuyed>();

            UserData.AddProductBuyed(productId, bundle.price, 1, ResolveReceipt(order, productId), bundle.GetEV());

            return IsRecorded(productId);
        }

        private static bool IsRecorded(string productId)
        {
            var bought = UserData.Data?.productBuyeds;
            if (bought == null)
                return false;

            for (var i = 0; i < bought.Count; i++)
            {
                if (bought[i].productId == productId)
                    return true;
            }

            return false;
        }

        private static string ResolveProductId(Order order)
        {
            var product = order?.CartOrdered?.Items()?.FirstOrDefault()?.Product;
            if (product != null)
                return product.definition.id;

            var info = order?.Info?.PurchasedProductInfo;
            return info != null && info.Count > 0 ? info[0].productId : null;
        }

        private static string ResolveReceipt(Order order, string productId)
        {
            var receipt = order?.Info?.Receipt;
            return string.IsNullOrEmpty(receipt) ? SyntheticReceiptPrefix + productId : receipt;
        }
    }
}
