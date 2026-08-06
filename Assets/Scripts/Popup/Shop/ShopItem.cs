using System;
using System.Collections;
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
        private Coroutine _offerShownRoutine;

        private void Awake()
        {
            buttonsBuy.ForEach(btnBuy => btnBuy.onClick.AddListener(OnClickBuy));
        }

        // Bị tắt = container quyết định KHÔNG trình bày gói này (hoặc popup đã đóng) -> huỷ lượt
        // log đang chờ và mở lại cờ cho lần hiện sau. Unity tự dừng coroutine khi object tắt.
        private void OnDisable()
        {
            _offerShownRoutine = null;
            _offerShownLogged = false;
        }

        private void OnEnable()
        {
            ScheduleOfferShown();
        }

        public void SetUp(BundleDetail data, Action callBack = null)
        {
            bundleDetail = data;
            Refresh();
            OnBuySuccess = callBack;

            // Item đang bật sẵn thì OnEnable không chạy lại -> tự đặt lịch ở đây.
            ScheduleOfferShown();
        }

        /// <summary>
        /// Hoãn iap_offer_shown sang cuối frame thay vì log ngay lúc item bật.
        ///
        /// Các container dựng layout bằng nhiều nhịp SetActive trong CÙNG một frame:
        /// MiniShopPopup.SetupInitialPacks tắt hết rồi bật lại cái được chọn (mà bật root popup
        /// cũng đã kích OnEnable của item còn sót từ lần mở trước) — log ngay thì ra HAI event cho
        /// một lần mở. LoseGameShop.Setup thì gọi SetUp cho MỌI item, và Refresh() bên trong SetUp
        /// tự bật object lên — log ngay thì đếm cả gói không hề được trình bày.
        ///
        /// Chờ hết frame rồi mới log: item nào bị tắt đi trong lúc dựng layout thì coroutine chết
        /// theo object và không log. Chỉ những gói THỰC SỰ còn hiện mới vào mẫu số Conversion (R33).
        /// </summary>
        private void ScheduleOfferShown()
        {
            if (_offerShownLogged || _offerShownRoutine != null || !gameObject.activeInHierarchy)
                return;

            _offerShownRoutine = StartCoroutine(LogOfferShownAfterLayout());
        }

        private IEnumerator LogOfferShownAfterLayout()
        {
            yield return null;   // để container dựng xong layout của frame này

            _offerShownRoutine = null;

            if (_offerShownLogged || bundleDetail == null || !gameObject.activeInHierarchy)
                yield break;

            _offerShownLogged = true;
            BallSort.Analytics.GameIapAnalytics.OfferShown(bundleDetail.productId, ResolveOfferWhere());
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

        // Gói chỉ mua được MỘT LẦN (remove_ads, starter pack) -> phải register là NonConsumable,
        // không thì store consume token và người chơi mất quyền khi cài lại máy.
        public bool oneTime;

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