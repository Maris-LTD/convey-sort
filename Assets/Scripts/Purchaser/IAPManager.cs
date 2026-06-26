using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using BallSort.OutGame;
using Electron.Eject;

namespace MNV
{
    public class IAPManager : Singleton<IAPManager>, IDetailedStoreListener
    {
        private IStoreController m_StoreController;

        private static IIapService Service => Eject.GetService<IIapService>();

        void Start()
        {
            InitializePurchasing();
        }

        void InitializePurchasing()
        {
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            foreach (var bundle in Service.GetBundles())
                builder.AddProduct(bundle.productId, ProductType.Consumable);

            UnityPurchasing.Initialize(this, builder);
        }

        public void BuyIAP(BundleDetail bundle)
        {
            if (m_StoreController == null)
            {
                Debug.LogWarning($"[IAPManager] Store not ready, cannot buy {bundle?.productId}");
                return;
            }

            m_StoreController.InitiatePurchase(bundle.productId);
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            Debug.Log("In-App Purchasing successfully initialized");
            m_StoreController = controller;
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            OnInitializeFailed(error, null);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            var errorMessage = $"Purchasing failed to initialize. Reason: {error}.";

            if (message != null)
            {
                errorMessage += $" More details: {message}";
            }

            Debug.Log(errorMessage);
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            var product = args.purchasedProduct;
            var bundle = Service.GetBundle(product.definition.id);

            if (bundle != null)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(bundle.Rewards.ToArray());
                RewardGranter.GrantAll(bundle.Rewards);
                UserData.AddProductBuyed(product.definition.id, bundle.price, 1, product.receipt, bundle.GetEV());
            }

            Debug.Log($"Purchase Complete - Product: {product.definition.id}");

            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            Debug.Log($"Purchase failed - Product: '{product.definition.id}', PurchaseFailureReason: {failureReason}");
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            Debug.Log($"Purchase failed - Product: '{product.definition.id}'," +
                $" Purchase failure reason: {failureDescription.reason}," +
                $" Purchase failure details: {failureDescription.message}");
        }
    }
}
