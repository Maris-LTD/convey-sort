using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using Dreamteck;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Ui;
using BallSort.Analytics;                                  // ToEventValue()
using PurchaseWhere = Games.Core.Economy.PurchaseWhere;

namespace MNV
{
    
    
    public class ShopItem : MonoBehaviour, IShopItem
    {
        [Inject] private readonly IIapService _iapService;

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

        // 'where' do container sở hữu gói khai báo (mỗi ShopItem chỉ nằm trong đúng 1 container).
        private PurchaseWhere _offerWhere = PurchaseWhere.Shop;
        private bool _offerWhereAssigned;

        public void Bind(string productId, PurchaseWhere where, Action onPurchased)
        {
            SetOfferWhere(where);
            SetUp(_iapService.GetBundle(productId), onPurchased);
        }

        public void SetOfferWhere(PurchaseWhere where)
        {
            _offerWhere = where;
            _offerWhereAssigned = true;
        }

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
            IapPriceCatalog.OnPricesUpdated -= RefreshPrice;
        }

        private void OnEnable()
        {
            ScheduleOfferShown();
            IapPriceCatalog.OnPricesUpdated += RefreshPrice;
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
            var where = ResolveOfferWhere();
            BallSort.Analytics.GameIapAnalytics.OfferShown(bundleDetail.productId, where);
        }

        private string ResolveOfferWhere()
        {
            // Chưa gán = container mới quên gọi SetOfferWhere -> cảnh báo thay vì âm thầm ghi sai 'where'.
            if (!_offerWhereAssigned)
                Debug.LogWarning($"[Analytics] ShopItem '{name}' chưa được container gán where -> mặc định shop.");

            return _offerWhere.ToEventValue();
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
}