using System;
using System.Collections.Generic;
using Amobear.Core;
using Cysharp.Threading.Tasks;
using Games.Core.Economy;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Games.Modules.Iap.Amobear
{
    public sealed class AmobearIapBackend : IIapBackend
    {
        private const float PricePollInterval = 0.5f;
        private const float PricePollTimeout = 25f;
        private const string ReceiptPrefix = "amobear:";

        private readonly Func<PurchaseWhere, string> _describeWhere;
        private readonly Dictionary<string, bool> _nonConsumable = new();
        private readonly HashSet<string> _inFlight = new();
        private IAPManager _manager;
        private bool _initialized;
        private bool _pricesReady;

        public AmobearIapBackend(Func<PurchaseWhere, string> describeWhere)
        {
            _describeWhere = describeWhere;
        }

        public bool IsReady => _initialized && _pricesReady;

        public event Action Connected;
        public event Action ProductsFetched;
        public event Action<IapOrder> PurchasePending;
        public event Action<string> PurchaseConfirmed;
        public event Action<IapFailure> PurchaseFailed;
        public event Action PurchaseDeferred
        {
            add { }
            remove { }
        }

        public event Action<IReadOnlyList<IapOwnedProduct>> OwnedProductsFetched;
        public event Action OwnedProductsFetchFailed
        {
            add { }
            remove { }
        }

        public void Connect()
        {
            _manager = AmobearIapHost.Create();
            Connected?.Invoke();
        }

        public void FetchProducts(IReadOnlyList<IapProductDefinition> products)
        {
            foreach (IapProductDefinition product in products)
            {
                string productId = product.Id;
                _nonConsumable[productId] = product.OneTime;
                _manager.AddProduct(product.OneTime ? ProductType.NonConsumable : ProductType.Consumable,
                    productId, productId, productId, ok => OnStoreGranted(productId, ok));
            }

            if (_initialized)
                return;

            Server.Get<OnIAPInitialized>().AddListener(OnInitialized);
            AmobearIapHost.Activate(_manager);
            _manager.Init();
        }

        public bool HasProduct(string productId)
        {
            return productId != null && _nonConsumable.ContainsKey(productId);
        }

        public bool TryGetLocalizedPrice(string productId, out string price)
        {
            price = _manager != null ? _manager.GetLocalizedPriceString(productId) : null;
            return IsRealPrice(price);
        }

        public void Purchase(string productId, PurchaseWhere where)
        {
            _inFlight.Add(productId);
            _manager.BuyProductID(productId, _describeWhere?.Invoke(where), ok => OnPurchaseResult(productId, ok));
        }

        public void Confirm(IapOrder order)
        {
        }

        public void RestoreTransactions(Action<bool> onDone)
        {
            _manager.RestorePurchases(success =>
            {
                Debug.Log($"[IAPManager] Restore done - Success: {success}");
                onDone?.Invoke(success);
            });
        }

        public void FetchOwnedProducts()
        {
            var owned = new List<IapOwnedProduct>();
            foreach (KeyValuePair<string, bool> product in _nonConsumable)
            {
                if (product.Value && _manager.CheckHasPurchased(product.Key))
                    owned.Add(new IapOwnedProduct(product.Key, null));
            }

            OwnedProductsFetched?.Invoke(owned);
        }

        private void OnInitialized()
        {
            if (_initialized)
                return;

            _initialized = true;
            WaitForStorePrices().Forget();
        }

        private async UniTaskVoid WaitForStorePrices()
        {
            float elapsed = 0f;
            while (elapsed < PricePollTimeout)
            {
                if (HasAnyRealPrice())
                {
                    _pricesReady = true;
                    ProductsFetched?.Invoke();
                    return;
                }

                elapsed += PricePollInterval;
                await UniTask.Delay(TimeSpan.FromSeconds(PricePollInterval), DelayType.Realtime);
            }

            Debug.LogWarning("[IAPManager] Amobear store returned no price - shop disabled");
        }

        private bool HasAnyRealPrice()
        {
            foreach (string productId in _nonConsumable.Keys)
            {
                if (TryGetLocalizedPrice(productId, out _))
                    return true;
            }

            return false;
        }

        private void OnPurchaseResult(string productId, bool ok)
        {
            _inFlight.Remove(productId);

            if (ok)
            {
                EmitPurchased(productId);
                return;
            }

            PurchaseFailed?.Invoke(new IapFailure(productId, IapFailReason.Unknown, "AmobearFailed", null));
        }

        private void OnStoreGranted(string productId, bool ok)
        {
            if (!ok || _inFlight.Contains(productId))
                return;

            if (_nonConsumable.TryGetValue(productId, out bool nonConsumable) && nonConsumable)
            {
                OwnedProductsFetched?.Invoke(new[] { new IapOwnedProduct(productId, null) });
                return;
            }

            EmitPurchased(productId);
        }

        private void EmitPurchased(string productId)
        {
            _nonConsumable.TryGetValue(productId, out bool nonConsumable);
            var order = new IapOrder(productId, null, ReceiptPrefix + productId + ":" + Guid.NewGuid().ToString("N"),
                (decimal)_manager.GetLocalizedPrice(productId), _manager.GetLocalizedCurrencyString(productId),
                nonConsumable);

            PurchasePending?.Invoke(order);
            PurchaseConfirmed?.Invoke(productId);
        }

        private static bool IsRealPrice(string price)
        {
            return !string.IsNullOrEmpty(price) && price != "$0.00" && price != "$0";
        }
    }
}
