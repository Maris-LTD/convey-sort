using System;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using Dreamteck;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using LoaGame = VCGames.LiveOps.Analytics.Game;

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

        private bool _offerShownLogged;

        private void Awake()
        {
            buttonsBuy.ForEach(btnBuy => btnBuy.onClick.AddListener(OnClickBuy));
        }

        // Reset khi item ẩn (đóng popup/đổi tab) -> lần mở sau mới log offer_shown lại.
        private void OnDisable()
        {
            _offerShownLogged = false;
        }

        public void SetUp(BundleDetail data, Action callBack = null)
        {
            bundleDetail = data;
            Refresh();
            OnBuySuccess = callBack;

            // iap_offer_shown: CHỈ 1 lần/lần mở. SetUp bị gọi lại khi RefreshItems (sau mỗi lần mua)
            // -> guard để không log trùng, tránh phồng mẫu số Conversion (R33).
            if (gameObject.activeSelf && !_offerShownLogged)
            {
                _offerShownLogged = true;
                BallSort.Analytics.GameIapAnalytics.OfferShown(data.productId, ResolveOfferWhere());
                // [Amore] hệ log thứ 2, độc lập: IapOpen (Status=1).
                BallSort.Analytics.Amore.AmoreLogger.IapOpen(ResolveAmorePosition(), data.productId);
            }
        }

        // [Amore] position của Amore chỉ có home/in_game/shop.
        private string ResolveAmorePosition()
        {
            if (GetComponentInParent<LoseGameShop>(true) != null) return BallSort.Analytics.Amore.AmoreLogger.Position.InGame;
            if (GetComponentInParent<MiniShopPopup>(true) != null) return BallSort.Analytics.Amore.AmoreLogger.Position.InGame;
            if (GetComponentInParent<BallSort.OutGame.ShopPage>(true) != null) return BallSort.Analytics.Amore.AmoreLogger.Position.Shop;
            return BallSort.Analytics.Amore.AmoreLogger.Position.Home;
        }

        // Xác định 'where' theo ĐÚNG LOẠI container chứa gói (không đoán chuỗi, không default mù).
        // Một ShopItem chỉ nằm trong đúng 1 container -> map 1-1 sang PurchaseWhere của registry.
        private string ResolveOfferWhere()
        {
            if (GetComponentInParent<MiniShopPopup>(true) != null)
                return LoaGame.PurchaseWhere.MiniShop;
            if (GetComponentInParent<LoseGameShop>(true) != null)
                return LoaGame.PurchaseWhere.OutOfMovesPopup;   // LoseGameShop nằm trong LosePopup/QuitPopup
            if (GetComponentInParent<Monetization.StarterPackOfferPopup>(true) != null)
                return LoaGame.PurchaseWhere.StarterPack;
            if (GetComponentInParent<Monetization.RemoveAdsOfferPopup>(true) != null)
                return LoaGame.PurchaseWhere.RemoveAdsOffer;
            if (GetComponentInParent<BallSort.OutGame.ShopPage>(true) != null)
                return LoaGame.PurchaseWhere.Shop;

            // Không khớp container nào đã biết -> cảnh báo để bổ sung, tạm trả shop.
            Debug.LogWarning($"[Analytics] ShopItem '{name}' không nằm trong container mua đã biết -> where=shop. Bổ sung mapping nếu có container mới.");
            return LoaGame.PurchaseWhere.Shop;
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

            if (txtPrice != null)
                txtPrice.text = $"{bundleDetail.price}$";
        }

        private void OnClickBuy()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnPurchase);
            IAPManager.Instance.BuyIAP(bundleDetail, OnBuySuccess, ResolveOfferWhere());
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

            if (productId.Contains("removeAds"))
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