using System;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using Dreamteck;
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
        [SerializeField] private Button[] buttonsBuy;

        [Header("Animations")] [SerializeField]
        private RectTransform mainContainer;
        
        [Header("Behaviour")]
        [SerializeReference] private IPackBehaviour packBehaviour;

        private Tween _animationTween;

        public event Action OnBuySuccess;
        public string Id => bundleDetail.productId;
        public BundleDetail BundleDetail => bundleDetail;
        public PackCategory Category => packBehaviour?.Category ?? PackCategory.Standard;
        
        private void SetActive()
        {
            var tmp = bundleDetail.levelUnlock <= UserData.Level;
            if (packBehaviour != null)
            {
                tmp = packBehaviour.ValidateActiveSelf(tmp);
            }
            gameObject.SetActive(tmp);
        }

        public bool ValidateShow()
        {
            var levelValid = bundleDetail.levelUnlock <= UserData.Level;
            return packBehaviour?.ValidateActiveSelf(levelValid) ?? levelValid;
        }

        private void Awake()
        {
            buttonsBuy.ForEach(btnBuy => btnBuy.onClick.AddListener(OnClickBuy));
        }

        private void OnEnable()
        {
            IapPriceCatalog.OnPricesUpdated += RefreshPrice;
        }

        private void OnDisable()
        {
            IapPriceCatalog.OnPricesUpdated -= RefreshPrice;
        }

        public void SetUp(BundleDetail data, Action callBack = null)
        {
            bundleDetail = data;
            Refresh();
            OnBuySuccess = callBack;
        }

        public void Refresh()
        {
            SetActive();
            SetVisual();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void SetVisual()
        {
            if (txtCoin != null)
                txtCoin.text = FormatNumberWithSpaces(bundleDetail.coinAmount);

            foreach (var txtBooster in txtBoosters)
            {
                txtBooster.text = "x" + bundleDetail.boostersAmount.ToString();
            }

            if (txtLive != null)
                txtLive.text = bundleDetail.timeLimitMin < 60 ? $"{bundleDetail.timeLimitMin}m" : $"{bundleDetail.timeLimitMin / 60}h";

            RefreshPrice();
        }

        private void RefreshPrice()
        {
            if (txtPrice == null || bundleDetail == null)
                return;

            txtPrice.text = IapPriceCatalog.TryGet(bundleDetail.productId, out var localizedPrice)
                ? localizedPrice
                : bundleDetail.price.ToString("0.##", CultureInfo.InvariantCulture) + "$";
        }

        private void OnClickBuy()
        {
            IAPManager.Instance.BuyIAP(bundleDetail, OnBuySuccess);
        }


        private string FormatNumberWithSpaces(double value)
        {
            return value.ToString("#,0.##", CultureInfo.InvariantCulture)
                        .Replace(",", " ");
        }

        public void OnSweepAnimation(float xOffset, float delay, float duration, AnimationCurve curve, bool autoSetActive = false)
        {
            mainContainer.anchoredPosition = new Vector2(xOffset, mainContainer.anchoredPosition.y);
            _animationTween?.Kill();
            _animationTween = DOTween.Sequence();
            if (autoSetActive)
            {
                gameObject.SetActive(true);
            }
            _animationTween = mainContainer.DOAnchorPosX(0, duration).SetEase(curve).SetDelay(delay);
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

        private List<RewardData> _rewards;

        public IReadOnlyList<RewardData> Rewards => _rewards ??= BuildRewards();

        public float GetEV()
        {
            float realValue = coinAmount + (GameConstant.Booster1_price +  GameConstant.Booster2_price + GameConstant.Booster3_price + GameConstant.Booster4_price) * boostersAmount;
            float saleValue = price * GameConstant.UsdToCoinRate;
            return (float)Math.Round(realValue/saleValue * 100, 2) ;
        }

        private List<RewardData> BuildRewards()
        {
            var rewards = new List<RewardData>();

            if (productId.Contains("remove_ads"))
            {
                rewards.Add(RewardData.RemoveAds());
            }
            
            if (coinAmount > 0)
                rewards.Add(RewardData.Coin(coinAmount));

            if (boostersAmount > 0)
            {
                rewards.Add(new RewardData(ItemType.Booster1, boostersAmount));
                rewards.Add(new RewardData(ItemType.Booster2, boostersAmount));
                rewards.Add(new RewardData(ItemType.Booster3, boostersAmount));
                rewards.Add(new RewardData(ItemType.Booster4, boostersAmount));
            }

            if (timeLimitMin > 0)
                rewards.Add(RewardData.Live(timeLimitMin));

            return rewards;
        }
    }
}