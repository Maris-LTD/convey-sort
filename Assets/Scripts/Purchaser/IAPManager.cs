using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace MNV
{
    public class IAPManager : Singleton<IAPManager>, IDetailedStoreListener
    {
        IStoreController m_StoreController; // The Unity Purchasing system.

        //Your products IDs. They should match the ids of your products in your store.
        private const string coinPack_1_99 = "coinPack_1_99";
        private const string coinPack_7_99 = "coinPack_7_99";
        private const string coinPack_14_99 = "coinPack_14_99";
        private const string coinPack_29_99 = "coinPack_29_99";
        private const string coinPack_54_99 = "coinPack_54_99";
        private const string coinPack_99_99 = "coinPack_99_99";

        private const string smallBunle = "small";
        private const string mediumBunle = "small";
        private const string largeBunle = "small";
        private const string megaBunle = "small";

        private BundleDetail bundleBuying;

        void Start()
        {
            InitializePurchasing();
        }

        void InitializePurchasing()
        {
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            //Add products that will be purchasable and indicate its type.
            builder.AddProduct(coinPack_1_99, ProductType.Consumable);
            builder.AddProduct(coinPack_7_99, ProductType.Consumable);
            builder.AddProduct(coinPack_14_99, ProductType.Consumable);
            builder.AddProduct(coinPack_29_99, ProductType.Consumable);
            builder.AddProduct(coinPack_54_99, ProductType.Consumable);
            builder.AddProduct(coinPack_99_99, ProductType.Consumable);

            builder.AddProduct(smallBunle, ProductType.Consumable);
            builder.AddProduct(mediumBunle, ProductType.Consumable);
            builder.AddProduct(largeBunle, ProductType.Consumable);
            builder.AddProduct(megaBunle, ProductType.Consumable);

            UnityPurchasing.Initialize(this, builder);
        }


        public void BuyIAP(BundleDetail bundle)
        {
            bundleBuying = bundle;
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
            //Retrieve the purchased product
            var product = args.purchasedProduct;

            //Add the purchased product to the players inventory
            if (product.definition.id == coinPack_1_99)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(1000));
                UserData.AddCoin(1000, true);
            }
            else if (product.definition.id == coinPack_7_99)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(5000));
                UserData.AddCoin(5000, true);
            }
            else if (product.definition.id == coinPack_14_99)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(10000));
                UserData.AddCoin(10000, true); 
            }
            else if (product.definition.id == coinPack_29_99)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(20000));
                UserData.AddCoin(20000, true);
            }
            else if (product.definition.id == coinPack_54_99)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(50000));
                UserData.AddCoin(50000, true);
            }
            else if (product.definition.id == coinPack_99_99)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(100000));
                UserData.AddCoin(100000, true);
            }
            else if (product.definition.id == smallBunle)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(RewardData.Coin(20000));
                UserData.AddCoin(20000, true);
            }
            else if (product.definition.id == mediumBunle)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup(
                    RewardData.Coin(20000),
                    RewardData.Booster1(1)
                    );
                UserData.AddCoin(20000, true);
            }
            else if (product.definition.id == largeBunle)
            {

            }
            else if (product.definition.id == megaBunle)
            {

            }

            if(bundleBuying != null)
                UserData.AddProductBuyed(product.definition.id, bundleBuying.price, 1, product.receipt, bundleBuying.GetEV());

            bundleBuying = null;

            Debug.Log($"Purchase Complete - Product: {product.definition.id}");

            //We return Complete, informing IAP that the processing on our side is done and the transaction can be closed.
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            bundleBuying = null;
            Debug.Log($"Purchase failed - Product: '{product.definition.id}', PurchaseFailureReason: {failureReason}");
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            bundleBuying = null;
            Debug.Log($"Purchase failed - Product: '{product.definition.id}'," +
                $" Purchase failure reason: {failureDescription.reason}," +
                $" Purchase failure details: {failureDescription.message}");
        }
    }
}