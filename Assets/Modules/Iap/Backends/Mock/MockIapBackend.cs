using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.Iap.Mock
{
    public class MockIapBackend : IIapBackend
    {
        public bool IsReady => true;

        public event Action Connected;
        public event Action ProductsFetched;
        public event Action<IapOrder> PurchasePending;
        public event Action<string> PurchaseConfirmed;
        public event Action<IapFailure> PurchaseFailed;
        public event Action PurchaseDeferred;
        public event Action<IReadOnlyList<IapOwnedProduct>> OwnedProductsFetched;
        public event Action OwnedProductsFetchFailed;

        public void Connect()
        {
            Connected?.Invoke();
        }

        public void FetchProducts(IReadOnlyList<IapProductDefinition> products)
        {
            ProductsFetched?.Invoke();
        }

        public bool HasProduct(string productId)
        {
            return false;
        }

        public bool TryGetLocalizedPrice(string productId, out string price)
        {
            price = "$0.00";
            return false;
        }

        public void Purchase(string productId, PurchaseWhere where)
        {
            PurchaseFailed?.Invoke(new IapFailure(productId, IapFailReason.UserCancelled, "Disabled", "IAP disabled on WebGL"));
        }

        public void Confirm(IapOrder order)
        {
        }

        public void RestoreTransactions(Action<bool> onDone)
        {
            onDone?.Invoke(true);
        }

        public void FetchOwnedProducts()
        {
            OwnedProductsFetched?.Invoke(Array.Empty<IapOwnedProduct>());
        }
    }
}
