using System;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Games.Modules.Iap.UnityPurchasing
{
    public sealed class UnityIapBackend : IIapBackend
    {
        private StoreController _store;
        private UnityIapProductFetcher _fetcher;
        private IPurchaseService _ownedPurchases;

        public bool IsReady => _fetcher != null && _fetcher.Fetched;

        public event Action Connected;
        public event Action ProductsFetched;
        public event Action<IapOrder> PurchasePending;
        public event Action<string> PurchaseConfirmed;
        public event Action<IapFailure> PurchaseFailed;
        public event Action PurchaseDeferred;
        public event Action<IReadOnlyList<IapOwnedProduct>> OwnedProductsFetched;
        public event Action OwnedProductsFetchFailed;

        public async void Connect()
        {
            try
            {
                _store = UnityIAPServices.StoreController();
                _fetcher = new UnityIapProductFetcher(_store);
                _fetcher.Succeeded += OnProductsFetched;

                _store.OnStoreConnected += OnStoreConnected;
                _store.OnStoreDisconnected += OnStoreDisconnected;
                _store.OnProductsFetched += _fetcher.OnFetched;
                _store.OnProductsFetchFailed += _fetcher.OnFailed;
                _store.OnPurchasePending += OnPurchasePending;
                _store.OnPurchaseFailed += OnPurchaseFailed;
                _store.OnPurchaseConfirmed += OnPurchaseConfirmed;
                _store.OnPurchaseDeferred += OnPurchaseDeferred;

                await _store.Connect();
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message + "\n" + e.StackTrace);
            }
        }

        public void FetchProducts(IReadOnlyList<IapProductDefinition> products)
        {
            _fetcher?.Fetch(products);
        }

        public bool HasProduct(string productId)
        {
            return _store != null && _store.GetProductById(productId) != null;
        }

        public bool TryGetLocalizedPrice(string productId, out string price)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            // FakeStore tra "$0.01" cho moi product -> bo qua de ShopItem dung gia trong config.
            price = null;
            return false;
#else
            price = _store?.GetProductById(productId)?.metadata?.localizedPriceString;
            return !string.IsNullOrEmpty(price);
#endif
        }

        public void Purchase(string productId, PurchaseWhere where)
        {
            _store.PurchaseProduct(productId);
        }

        public void Confirm(IapOrder order)
        {
            if (order?.BackendHandle is PendingOrder pending)
                _store.ConfirmPurchase(pending);
        }

        public void RestoreTransactions(Action<bool> onDone)
        {
            _store.RestoreTransactions((success, error) =>
            {
                Debug.Log($"[IAPManager] Restore done - Success: {success}, Error: {error}");
                onDone?.Invoke(success);
            });
        }

        public void FetchOwnedProducts()
        {
            if (_ownedPurchases == null)
            {
                _ownedPurchases = UnityIAPServices.DefaultPurchase();
                _ownedPurchases.OnPurchasesFetched += OnPurchasesFetched;
                _ownedPurchases.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
            }

            _ownedPurchases.FetchPurchases();
        }

        private void OnStoreConnected()
        {
            Connected?.Invoke();
        }

        private void OnProductsFetched()
        {
            ProductsFetched?.Invoke();
        }

        private void OnPurchasePending(PendingOrder order)
        {
            Product product = UnityIapOrders.FirstProduct(order);
            if (product == null)
            {
                Debug.LogWarning("[IAPManager] Purchase pending but order has no product");
                return;
            }

            PurchasePending?.Invoke(UnityIapOrders.ToIapOrder(order, product));
        }

        private void OnPurchaseConfirmed(Order order)
        {
            Product product = UnityIapOrders.FirstProduct(order);
            if (product == null)
            {
                Debug.LogWarning("[IAPManager] Purchase confirmed but order has no product");
                return;
            }

            PurchaseConfirmed?.Invoke(product.definition.id);
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            string productId = UnityIapOrders.FirstProduct(order)?.definition.id;
            PurchaseFailed?.Invoke(new IapFailure(productId, UnityIapOrders.MapFailReason(order.FailureReason),
                order.FailureReason.ToString(), order.Details));
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            PurchaseDeferred?.Invoke();
        }

        private void OnPurchasesFetched(Orders orders)
        {
            OwnedProductsFetched?.Invoke(UnityIapOrders.ToOwned(orders));
        }

        private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
        {
            OwnedProductsFetchFailed?.Invoke();
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription description)
        {
            Debug.LogWarning($"[IAPManager] Store disconnected: {description.message}");
        }
    }
}
