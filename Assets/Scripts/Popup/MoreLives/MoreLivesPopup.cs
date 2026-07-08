using BallSort;
using BallSort.Adapter;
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

        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        
        private int _refillCoin;
        
        protected override void Awake()
        {
            base.Awake();
            _refillCoin = GameConfigAdapter.CoinRefillLives;
            coinRefillText.text = _refillCoin.ToString();
        }

        private void OnEnable()
        {
            btnGetMore.gameObject.SetActive(_gameAdsService.CanShowReward(RewardPlacement.RefillLives));
        }

        private void Start()
        {
            btnGetMore.onClick.AddListener(OnBuyAds);
            btnReFill.onClick.AddListener(OnBuyCoin);
        }

        private void OnBuyCoin()
        {
            if (_gameCoinData.SpendCoin(_refillCoin))
            {
                UserData.AddLife(5);
                if (_onHideComplete != null)
                    HideAndInvokeCallback();
            }
        }

        private void OnBuyAds()
        {
            _gameAdsService.TryShowReward(
                RewardPlacement.RefillLives,
                () => {
                    UserData.AddLife(1);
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
    }
}