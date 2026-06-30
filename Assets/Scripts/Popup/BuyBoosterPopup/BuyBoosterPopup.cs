using BallSort;
using BallSort.Adapter;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/BuyBoosterPopup")]
    public class BuyBoosterPopup : PopupBase
    {
        [SerializeField] private Button btnGetMore;
        [SerializeField] private Button btnBuy;
        [SerializeField] private TMP_Text coinBuyText;
        [SerializeField] private TMP_Text boosterQuantityText;
        [SerializeField] private Image boosterIcon;
        [SerializeField] private BoosterConfigData boosterConfigData;

        [Inject] private readonly IGameAdsService _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IEventBus _eventBus;

        private BoosterType _boosterType;
        private int _quantityPerPurchase;
        private int _totalCoinCost;

        protected override void Awake()
        {
            base.Awake();
            btnGetMore.onClick.AddListener(OnBuyAds);
            btnBuy.onClick.AddListener(OnBuyCoin);
        }

        private void OnDestroy()
        {
            btnGetMore.onClick.RemoveListener(OnBuyAds);
            btnBuy.onClick.RemoveListener(OnBuyCoin);
        }

        public void Setup(BoosterType boosterType)
        {
            _boosterType = boosterType;
            _quantityPerPurchase = GameConfigAdapter.BoosterPerPurchase;
            _totalCoinCost = _quantityPerPurchase * BoosterPriceConfig.GetCoinPrice(boosterType);
            coinBuyText.text = _totalCoinCost.ToString();

            if (boosterQuantityText != null)
                boosterQuantityText.text = $"x{_quantityPerPurchase}";

            if (boosterIcon != null)
            {
                var config = boosterConfigData != null ? boosterConfigData.GetConfig(boosterType) : null;
                if (config != null)
                    boosterIcon.sprite = config.unlockedIconSprite;
            }

            RefreshAdsButton();
        }

        private void OnEnable()
        {
            RefreshAdsButton();
        }

        private void RefreshAdsButton()
        {
            btnGetMore.gameObject.SetActive(_gameAdsService.CanShowReward(ToRewardPlacement(_boosterType)));
        }

        private void OnBuyCoin()
        {
            if (_gameCoinData.SpendCoin(_totalCoinCost))
            {
                GrantBooster(_quantityPerPurchase);
            }
        }

        private void OnBuyAds()
        {
            _gameAdsService.TryShowReward(
                ToRewardPlacement(_boosterType),
                () => GrantBooster(1),
                null);
        }

        private void GrantBooster(int quantity)
        {
            _eventBus.Publish(new BoosterPurchasedEvent
            {
                type = _boosterType,
                quantity = quantity
            });
        }

        private static RewardPlacement ToRewardPlacement(BoosterType boosterType)
        {
            return boosterType switch
            {
                BoosterType.Undo => RewardPlacement.BoosterUndo,
                BoosterType.Shuffle => RewardPlacement.BoosterShuffle,
                BoosterType.AddSlot => RewardPlacement.BoosterAddSlot,
                BoosterType.RemoveColor => RewardPlacement.BoosterRemoveColor,
                _ => RewardPlacement.BoosterUndo
            };
        }
    }
}
