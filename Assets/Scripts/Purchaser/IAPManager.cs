using AdjustSdk;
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
        private Dictionary<string, (BundleDetail bundle, PendingOrder order)> _pendingValidation = new();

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
                m_StoreController.OnPurchaseConfirmed += OnPurchaseConfirmed;
                m_StoreController.OnPurchaseDeferred += OnPurchaseDeferred;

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
                    PopupManager.Instance.Show<PurchaseProcessingPopup>();
                    _pendingValidation[productId] = (bundle, order);
                    ValidatePurchase(productId, bundle, order);
                }
            }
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
            {
                _onPurchaseSuccess.Remove(product.definition.id);
                _pendingValidation.Remove(product.definition.id);
            }

            ShowPurchaseFailed();

            Debug.LogWarning($"[IAPManager] Purchase failed - Product: '{product?.definition.id}', " +
                $"Reason: {order.FailureReason}, Details: {order.Details}");
        }

        private void OnPurchaseConfirmed(Order order)
        {
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            if (product != null)
            {
                InvokePurchaseSuccess(product.definition.id);
                _pendingValidation.Remove(product.definition.id);
            }
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            HidePurchaseProcessing();
            Debug.Log("[IAPManager] Purchase deferred");
        }

        private void HidePurchaseProcessing()
        {
            PopupManager.Instance.Hide<PurchaseProcessingPopup>();
        }

        private void ShowPurchaseFailed()
        {
            HidePurchaseProcessing();
            PopupManager.Instance.Get<PurchaseFailedPopup>().Setup();
            PopupManager.Instance.Show<PurchaseFailedPopup>();
        }

        private void OnProductsFetched(List<Product> products)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            // FakeStore tra "$0.01" cho moi product -> bo qua de ShopItem dung gia trong config.
            IapPriceCatalog.SetPrices(null);
#else
            var prices = new Dictionary<string, string>(products.Count);
            foreach (var product in products)
            {
                var localizedPrice = product?.metadata?.localizedPriceString;
                if (!string.IsNullOrEmpty(localizedPrice))
                    prices[product.definition.id] = localizedPrice;
            }

            IapPriceCatalog.SetPrices(prices);
#endif
        }

        private void OnProductsFetchFailed(ProductFetchFailed failure)
        {
            Debug.LogWarning($"[IAPManager] Products fetch failed: {failure.FailureReason}");
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription description)
        {
            Debug.LogWarning($"[IAPManager] Store disconnected: {description.message}");
        }

        private void ValidatePurchase(string productId, BundleDetail bundle, PendingOrder order)
        {
#if UNITY_EDITOR
            GrantPurchaseReward(bundle, productId, order);
            m_StoreController.ConfirmPurchase(order);
#else
            AdjustPlayStorePurchase purchase = new AdjustPlayStorePurchase(productId, order.Info.Receipt);
            Adjust.VerifyPlayStorePurchase(purchase, (verificationResult) =>
            {
                Debug.Log("Verification status: " + verificationResult.VerificationStatus);
                Debug.Log("Code: " + verificationResult.Code);
                Debug.Log("Message: " + verificationResult.Message);

                var status = verificationResult?.VerificationStatus?.Trim().ToLowerInvariant() ?? "no_result";
                if (status == "passed" || status == "success" || status == "verified")
                {
                    GrantPurchaseReward(bundle, productId, order);
                    m_StoreController.ConfirmPurchase(order);
                }
                else
                {
                    _onPurchaseSuccess.Remove(productId);
                    _pendingValidation.Remove(productId);
                    ShowPurchaseFailed();
                    Debug.Log("Purchase verification failed.");
                }
            });
#endif
        }

        private void GrantPurchaseReward(BundleDetail bundle, string productId, PendingOrder order)
        {
            HidePurchaseProcessing();
            PopupManager.Instance.Show<RewardPopup>().Setup("Purchase Success!",bundle.Rewards.ToArray());
            RewardGranter.GrantAll(bundle.Rewards);
            UserData.AddProductBuyed(productId, bundle.price, 1, order.Info.Receipt, bundle.GetEV());
        }
    }
}
