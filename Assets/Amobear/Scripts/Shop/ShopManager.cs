using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;
using System;
using Amobear.Core;

namespace ColorAMBPuzzle
{
    public partial class ShopManager : SingletonMono<ShopManager>
    {
        private void OnEnable()
        {
            Server.Get<OnIAPInitialized>().AddListener(InitProductID);
        }

        private void OnDisable()
        {
            Server.Get<OnIAPInitialized>().RemoveListener(InitProductID);
        }

        [SerializeField] private ShopData m_listCoinPacks;
        [SerializeField] private ShopData m_listBundlePack;
        [SerializeField] private ShopData m_listRemoveAdsPacks;
        [SerializeField] private ShopData m_listDataShop;
        [SerializeField] private ShopData m_listFailOffer;

        
        public bool HasPurchasedNoAdsPack
        {
            get => PlayerPrefs.GetInt(Constant.PlayerPrefs.HAS_PURCHASED_NO_ADS_PACK, 0) > 0;
            set => PlayerPrefs.SetInt(Constant.PlayerPrefs.HAS_PURCHASED_NO_ADS_PACK, value ? 1 : 0);
        }

        public void InitProductID()
        {
            foreach (var item in m_listCoinPacks.listShopPack)
            {
                IAPManager.Instance.AddProduct(item.type, item.id, item.googleID, item.appleID, (Success) =>
                {
                    if (Success)
                    {

                    }
                });
            }

            foreach (var item in m_listBundlePack.listShopPack)
            {
                IAPManager.Instance.AddProduct(item.type, item.id, item.googleID, item.appleID, (Success) =>
                {
                    if (Success)
                    {

                    }
                });
            }

            foreach (var item in m_listDataShop.listShopPack)
            {
                IAPManager.Instance.AddProduct(item.type, item.id, item.googleID, item.appleID, (Success) =>
                {
                    if (Success)
                    {

                    }
                });
            }

            foreach (var item in m_listRemoveAdsPacks.listShopPack)
            {
                IAPManager.Instance.AddProduct(item.type, item.id, item.googleID, item.appleID, (Success) =>
                {
                    if (Success)
                    {
                        Debug.Log("Removed ads");
                        HasPurchasedNoAdsPack = true;
                    }
                });
            }

            foreach (var item in m_listFailOffer.listShopPack)
            {
                IAPManager.Instance.AddProduct(item.type, item.id, item.googleID, item.appleID, (Success) =>
                {
                    if (Success)
                    {

                    }
                });
            }
        }
        public void RestorePurchases()
        {
            IAPManager.Instance.RestorePurchases((ok) =>
            {
                if (ok)
                {
                    if (IAPManager.Instance.CheckHasPurchased(Constant.PlayerPrefs.NO_ADS_PACK))
                    {
                        Debug.Log("NoAds has restore.");
                        HasPurchasedNoAdsPack = true;
                        Server.Get<OnBuyNoAds>().Dispatch();
                        return;
                    }
                }
            });
        }
    }
}
