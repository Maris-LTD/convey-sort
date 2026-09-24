using BallSort;
using BallSort.Adapter;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Games.Modules.GameFlow;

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

        [Inject] private readonly IGameAds _gameAdsService;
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
            coinBuyText.text = "<sprite=0>" + _totalCoinCost;

            if (boosterQuantityText != null)
                boosterQuantityText.text = $"+{_quantityPerPurchase}";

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

            // ad_offered đúng lúc NÚT HIỆN RA (docs). Chỉ bắn ở OnEnable — RefreshAdsButton còn được
            // gọi từ Setup() nên đặt trong đó sẽ đếm dư 2 lần mỗi lần mở popup.
            if (btnGetMore.gameObject.activeSelf)
                _gameAdsService.NotifyRewardOffered(AdPlacementIds.Of(ToRewardPlacement(_boosterType)));
        }

        private void RefreshAdsButton()
        {
            btnGetMore.gameObject.SetActive(_gameAdsService.CanShowReward(AdPlacementIds.Of(ToRewardPlacement(_boosterType))));
        }

        private void OnBuyCoin()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnBuyBooster);
            if (_gameCoinData.SpendCoin(_totalCoinCost, VCGames.LiveOps.Analytics.Game.Sink.BuyBooster))
            {
                GrantBooster(_quantityPerPurchase, VCGames.LiveOps.Analytics.Game.Source.Coin);
            }
            else
            {
                PopupManager.Instance.Show<Games.Modules.Shop.MiniShopPopup>();
            }
        }

        private void OnBuyAds()
        {
            BallSort.Analytics.GameScreenAnalytics.Click(
                VCGames.LiveOps.Analytics.Game.ElementId.BtnWatchAd);
            _gameAdsService.TryShowReward(
                AdPlacementIds.Of(ToRewardPlacement(_boosterType)),
                () => GrantBooster(1, VCGames.LiveOps.Analytics.Game.Source.RewardedAd),
                null);
        }

        private void GrantBooster(int quantity, string source)
        {
            _eventBus.Publish(new BoosterPurchasedEvent
            {
                type = _boosterType,
                quantity = quantity,
                source = source
            });

            Hide();
            FlyBooster(quantity);
        }

        private void FlyBooster(int quantity)
        {
            if (GameServices.RewardFly == null)
            {
                _eventBus.Publish(new BoosterFlyCompletedEvent { type = _boosterType });
                return;
            }

            BoosterType type = _boosterType;
            Sprite icon = boosterConfigData != null ? boosterConfigData.GetConfig(type)?.unlockedIconSprite : null;

            GameServices.RewardFly.Fly(new RewardFlyRequest
            {
                RewardId = RewardIds.Booster,
                TargetId = ToRewardTargetId(type),
                Amount = quantity,
                PresentFirst = true,
                From = boosterIcon.rectTransform,
                IconOverride = icon,
                OnItemArrived = _ => _eventBus.Publish(new BoosterItemArrivedEvent { type = type }),
                OnComplete = () => _eventBus.Publish(new BoosterFlyCompletedEvent { type = type })
            });
        }

        private static RewardTargetId ToRewardTargetId(BoosterType boosterType)
        {
            return boosterType switch
            {
                BoosterType.Undo => RewardTargetId.BoosterUndo,
                BoosterType.Shuffle => RewardTargetId.BoosterShuffle,
                BoosterType.AddSlot => RewardTargetId.BoosterAddSlot,
                BoosterType.RemoveColor => RewardTargetId.BoosterRemoveColor,
                _ => RewardTargetId.BoosterUndo
            };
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
