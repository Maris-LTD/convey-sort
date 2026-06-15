using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class ShopItem : MonoBehaviour
    {
        [Header("Inofrmation")]
        [SerializeField] private BundleDetail bundleDetail;
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI txtCoin;
        [SerializeField] private TextMeshProUGUI[] txtBoosters;
        [SerializeField] private TextMeshProUGUI txtLive;
        [SerializeField] private TextMeshProUGUI txtPrice;
        [SerializeField] private Button btnBuy;

        private void OnEnable()
        {
            gameObject.SetActive(bundleDetail.levelUnlock <= UserData.Level);
        }

        private void Awake()
        {
            btnBuy.onClick.AddListener(OnClickBuy);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (txtCoin != null)
                txtCoin.text = FormatNumberWithSpaces(bundleDetail.coinAmount);

            foreach (var txtBooster in txtBoosters)
            {
                txtBooster.text = bundleDetail.boostersAmount.ToString();
            }

            if (txtLive != null)
                txtLive.text = bundleDetail.timeLimitMin < 60 ? $"{bundleDetail.timeLimitMin}m" : $"{bundleDetail.timeLimitMin / 60}h";

            if (txtPrice != null)
                txtPrice.text = $"{bundleDetail.price}$";
        }

        private void OnClickBuy()
        {
            IAPManager.Instance.BuyIAP(bundleDetail);
        }


        private string FormatNumberWithSpaces(double value)
        {
            return value.ToString("#,0.##", CultureInfo.InvariantCulture)
                        .Replace(",", " ");
        }
    }

    [Serializable]
    public class BundleDetail
    {
        public string productId;
        public int levelUnlock;
        public int coinAmount;
        public int boostersAmount;
        public int timeLimitMin;
        public float price;
        public float GetEV()
        {
            float realValue = coinAmount + (GameConstant.Booster1_price +  GameConstant.Booster2_price + GameConstant.Booster3_price + GameConstant.Booster4_price) * boostersAmount;
            float saleValue = price * GameConstant.UsdToCoinRate;
            return (float)Math.Round(realValue/saleValue * 100, 2) ;
        }
    }
}