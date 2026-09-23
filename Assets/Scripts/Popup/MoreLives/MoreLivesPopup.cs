using BallSort;
using BallSort.Adapter;
using BallSort.GameFlow;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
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
            var canShowReward = _gameAdsService.CanShowReward(RewardPlacement.RefillLives);
            btnGetMore.gameObject.SetActive(canShowReward);

            // RefreshBtn TRƯỚC: khi đầy/vô hạn mạng nó tắt btnGetMore, mà ad_offered chỉ được tính
            // khi nút thật sự hiện ra — bắn trước sẽ đếm dư mỗi lần mở popup lúc full life.
            RefreshBtn();

            // ad_offered đúng lúc NÚT HIỆN RA (docs), không phải lúc bấm. OnEnable chạy 1 lần/1 lần
            // mở popup nên không cần guard chống trùng.
            if (canShowReward && btnGetMore.gameObject.activeSelf)
                _gameAdsService.NotifyRewardOffered(RewardPlacement.RefillLives);
        }

        private void Start()
        {
            btnGetMore.onClick.AddListener(OnBuyAds);
            btnReFill.onClick.AddListener(OnBuyCoin);
        }

        private void OnBuyCoin()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnRefillLife);
            if (_gameCoinData.SpendCoin(_refillCoin, VCGames.LiveOps.Analytics.Game.Sink.RefillLife))
            {
                // AddLife tự log phần thực nhận (chặn trần MAX_LIFE) với source truyền vào.
                UserData.AddLife(5, source: VCGames.LiveOps.Analytics.Game.Source.Coin);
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
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnWatchAd);
            _gameAdsService.TryShowReward(
                RewardPlacement.RefillLives,
                () => {
                    UserData.AddLife(1, source: VCGames.LiveOps.Analytics.Game.Source.RewardedAd);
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

            if (!_gameAdsService.CanShowReward(RewardPlacement.RefillLives))
            {
                btnGetMore.gameObject.SetActive(false);
            }
        }
    }
}