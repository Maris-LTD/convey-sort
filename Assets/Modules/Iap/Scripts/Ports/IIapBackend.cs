using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.Iap
{
    public interface IIapBackend
    {
        bool IsReady { get; }

        event Action Connected;
        event Action ProductsFetched;
        event Action<IapOrder> PurchasePending;
        event Action<string> PurchaseConfirmed;
        event Action<IapFailure> PurchaseFailed;
        event Action PurchaseDeferred;
        event Action<IReadOnlyList<IapOwnedProduct>> OwnedProductsFetched;
        event Action OwnedProductsFetchFailed;

        void Connect();
        void FetchProducts(IReadOnlyList<IapProductDefinition> products);
        bool HasProduct(string productId);
        bool TryGetLocalizedPrice(string productId, out string price);
        void Purchase(string productId, PurchaseWhere where);
        void Confirm(IapOrder order);
        void RestoreTransactions(Action<bool> onDone);
        void FetchOwnedProducts();
    }
}
