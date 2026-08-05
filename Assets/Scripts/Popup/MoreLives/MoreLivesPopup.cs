using BallSort;
using BallSort.Adapter;
using BallSort.GameFlow;
using Electron.Eject;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/MoreLives")]
    public class MoreLivesPopup : PopupBase
    {
        [SerializeField] private Button btnGetMore;
        [SerializeField] private Button btnReFill;
        [SerializeField] private TMP_Text coinRefillText;
        [SerializeField] private GameObject btnOk;
        
        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameLiveData _gameLiveData;
        [Inject] private readonly IGameContextService _gameContext;
        
        private int _refillCoin;
        
        protected override void Awake()
        {
            base.Awake();
            _refillCoin = GameConfigAdapter.CoinRefillLives;
            coinRefillText.text = "<sprite=0>" + _refillCoin;
        }

        private void OnEnable()
        {
            btnGetMore.gameObject.SetActive(_gameAdsService.CanShowReward(RewardPlacement.RefillLives));
            
            RefreshBtn();
        }

        private void Start()
        {
            btnGetMore.onClick.AddListener(OnBuyAds);
            btnReFill.onClick.AddListener(OnBuyCoin);
        }

        private void OnBuyCoin()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnRefillLife);
            if (_gameCoinData.SpendCoin(_refillCoin))
            {
                BallSort.Analytics.GameEconomyAnalytics.Spend(
                    VCGames.LiveOps.Analytics.Game.ResourceType.Coin, _refillCoin,
                    VCGames.LiveOps.Analytics.Game.Sink.RefillLife);
                UserData.AddLife(5);
                // [Amore] hệ log thứ 2, độc lập: tiêu coin + tăng life (source=coin).
                BallSort.Analytics.Amore.AmoreLogger.Coin(-_refillCoin, BallSort.Analytics.Amore.AmoreLogger.CoinSource.RefillLife);
                BallSort.Analytics.Amore.AmoreLogger.Life(5, BallSort.Analytics.Amore.AmoreLogger.LifeSource.Coin);
                RefreshBtn();
                if (_onHideComplete != null)
                    HideAndInvokeCallback();
                return;
            }

            HandleNotEnoughCoin();
        }

        private void HandleNotEnoughCoin()
        {
            if (_gameContext.IsInGame)
            {
                PopupManager.Instance.Show<MiniShopPopup>();
            }
            else
            {
                Hide();
                PageManager.Instance.Open(PageType.Shop);
            }
        }

        private void OnBuyAds()
        {
            _gameAdsService.TryShowReward(
                RewardPlacement.RefillLives,
                () => {
                    UserData.AddLife(1);
                    // [Amore] hệ log thứ 2, độc lập: life nhận từ ads (source=ads_more_life).
                    BallSort.Analytics.Amore.AmoreLogger.Life(1, BallSort.Analytics.Amore.AmoreLogger.LifeSource.AdsMoreLife);
                    RefreshBtn();
                    if (_onHideComplete != null)
                        HideAndInvokeCallback();
                },
                null);
        }

        public MoreLivesPopup SetOnClose(System.Action callback)
        {
            SetOnHideComplete(callback);
            return this;
        }

        private void RefreshBtn()
        {
            if (_gameLiveData.IsUnlimitedLive || _gameLiveData.IsMaxLive)
            {
                btnReFill.gameObject.SetActive(false);
                btnGetMore.gameObject.SetActive(false);
                btnOk.gameObject.SetActive(true);
            }
            else
            {
                btnReFill.gameObject.SetActive(true);
                btnOk.gameObject.SetActive(false);
            }
        }
    }
}