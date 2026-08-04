using AdjustSdk;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using BallSort.OutGame;
using Electron.Eject;
using LiveOpsSdk = VCGames.LiveOps.Analytics;          // alias: tránh đụng UnityEngine.Purchasing.ProductType
using LoaGame = VCGames.LiveOps.Analytics.Game;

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

            // Chỉ log fail sau khi luồng thanh toán đã khởi động (đúng chỗ này), không log khi đóng popup.
            LiveOpsSdk.LiveOpsAnalytics.Iap.PurchaseFailed(
                product?.definition.id, LoaGame.PurchaseWhere.Shop, order.FailureReason.ToString());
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
            RewardGranter.GrantAll(bundle.Rewards, LoaGame.Source.Iap);
            UserData.AddProductBuyed(productId, bundle.price, 1, order.Info.Receipt, bundle.GetEV());

            // Analytics IAP: dùng giá THẬT từ store (micros tiền tệ bản địa) + TransactionID store,
            // KHÔNG dùng bundle.price nội bộ. SDK tự dedup theo transaction_id + set purchase_number.
            var product = order.CartOrdered.Items().FirstOrDefault()?.Product;
            var meta = product?.metadata;
            LiveOpsSdk.LiveOpsAnalytics.Iap.Purchase(new LiveOpsSdk.IapTransaction
            {
                TransactionId = order.Info.TransactionID,
                ProductId = productId,
                ProductType = product != null && product.definition.type == ProductType.NonConsumable
                    ? LiveOpsSdk.ProductType.NonConsumable
                    : LiveOpsSdk.ProductType.Consumable,
                PriceLocalMicros = meta != null ? LiveOpsSdk.IapAnalytics.Micros(meta.localizedPrice) : 0,
                CurrencyLocal = meta?.isoCurrencyCode,
                Quantity = 1,
                // TODO(analytics): thread nơi mua thật (shop/mini_shop/out_of_moves_popup/...) từ call-site BuyIAP.
                Where = LoaGame.PurchaseWhere.Shop,
            });
        }
    }
}
