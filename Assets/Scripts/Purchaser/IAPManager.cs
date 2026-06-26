using System;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using BallSort.OutGame;
using Electron.Eject;

namespace MNV
{
    public class IAPManager : Singleton<IAPManager>
    {
        private StoreController m_StoreController;

        private readonly Dictionary<string, Action> _onPurchaseSuccess = new();

        private static IIapService Service => Eject.GetService<IIapService>();

        void Start()
        {
            InitializePurchasing();
        }

        async void InitializePurchasing()
        {
            try
            {
                m_StoreController = UnityIAPServices.StoreController();

                m_StoreController.OnStoreConnected += OnStoreConnected;
                m_StoreController.OnStoreDisconnected += OnStoreDisconnected;
                m_StoreController.OnProductsFetched += OnProductsFetched;
                m_StoreController.OnProductsFetchFailed += OnProductsFetchFailed;
                m_StoreController.OnPurchasePending += OnPurchasePending;
                m_StoreController.OnPurchaseFailed += OnPurchaseFailed;

                await m_StoreController.Connect();
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message + "\n" + e.StackTrace);
            }
        }

        private void OnStoreConnected()
        {
            var productDefinitions = Service.GetBundles()
                .Select(bundle => new ProductDefinition(bundle.productId, ProductType.Consumable))
                .ToList();

            m_StoreController.FetchProducts(productDefinitions);
        }

        public void BuyIAP(BundleDetail bundle, Action onSuccess = null)
        {
            if (m_StoreController == null)
            {
                Debug.LogWarning($"[IAPManager] Store not ready, cannot buy {bundle?.productId}");
                return;
            }

            if (onSuccess != null)
                _onPurchaseSuccess[bundle.productId] = onSuccess;

            m_StoreController.PurchaseProduct(bundle.productId);
        }

        private void OnPurchasePending(PendingOrder order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product != null)
            {
                var productId = product.definition.id;
                var bundle = Service.GetBundle(productId);

                if (bundle != null)
                {
                    PopupManager.Instance.Show<RewardPopup>().Setup(bundle.Rewards.ToArray());
                    RewardGranter.GrantAll(bundle.Rewards);
                    UserData.AddProductBuyed(productId, bundle.price, 1, order.Info.Receipt, bundle.GetEV());
                }

                InvokePurchaseSuccess(productId);
            }

            m_StoreController.ConfirmPurchase(order);
        }

        private void InvokePurchaseSuccess(string productId)
        {
            if (_onPurchaseSuccess.Remove(productId, out var callback))
                callback?.Invoke();
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product != null)
                _onPurchaseSuccess.Remove(product.definition.id);

            Debug.LogWarning($"[IAPManager] Purchase failed - Product: '{product?.definition.id}', " +
                $"Reason: {order.FailureReason}, Details: {order.Details}");
        }

        // Subscribed only to silence SDK warnings about missing listeners on Connect/FetchProducts.
        private void OnProductsFetched(List<Product> products) { }

        private void OnProductsFetchFailed(ProductFetchFailed failure)
        {
            Debug.LogWarning($"[IAPManager] Products fetch failed: {failure.FailureReason}");
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription description)
        {
            Debug.LogWarning($"[IAPManager] Store disconnected: {description.message}");
        }
    }
}
