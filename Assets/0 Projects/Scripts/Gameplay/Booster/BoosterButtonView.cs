using System;
using System.Collections.Generic;
using BallSort;
using BallSort.Adapter;
using BallSort.Common.Command;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Games.Modules.GameFlow;

namespace BallSort.Gameplay
{
    public class BoosterButtonView : MonoBehaviour
    {
        [Header("Locked Group")]
        [SerializeField] private GameObject lockedGroup;
        [SerializeField] private Image lockedMainIcon;
        [SerializeField] private Image lockedBg;
        [SerializeField] private TMP_Text unlockedLevelText;
        
        [Header("Unlocked Group")]
        [SerializeField] private GameObject unlockedGroup;
        [SerializeField] private Image unlockedMainIcon;
        [SerializeField] private Image unlockedBg;
        [SerializeField] private TMP_Text numberText;
        [SerializeField] private GameObject plusIcon;
        [SerializeField] private GameObject plusImage;
        [SerializeField] private GameObject freeTag;
        [SerializeField] private TMP_Text priceText;

        [Header("Undo Availability")]
        [SerializeField] private ImageStateSprite undoBackground;
        [SerializeField] private ImageStateSprite undoForeground;

        [Header("Refs")]
        [SerializeField] private List<Button> clickButton;

        private BoosterType _type;
        private IDisposable _quantitySubscription;
        private IDisposable _focusSubscription;
        private IDisposable _consumedSubscription;
        private IDisposable _purchasedSubscription;
        private int _levelUnlock;
        private bool _isFree;
        private bool _isUnlocked;
        private int _quantity;
        private bool _isInputFocused;
        private CommandManager _commandManager;
        private bool _canUseUndo;
        private Sprite _iconEnabledSprite;
        private Sprite _iconDisabledSprite;

        [Inject] private readonly IGameStatusService _gameStatusService;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameToast _toast;
        [Inject] private readonly IGameAds _gameAdsService;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IBallSortBoosterData _gameBoosterData;
        
        private int _quantityPerPurchase;
        private int _totalCoinCost;
        
        private void Awake()
        {
            if (clickButton != null)
            {
                clickButton.ForEach(x => x.onClick.AddListener(OnButtonClick));
            }
        }

        private void Start()
        {
            _quantitySubscription = _eventBus.SubscribeAsDisposable<BoosterQuantityChangedEvent>(OnQuantityChanged);
            _focusSubscription = _eventBus.SubscribeAsDisposable<BoosterFocusEvent>(OnBoosterFocus);
            _consumedSubscription = _eventBus.SubscribeAsDisposable<BoosterConsumedEvent>(OnBoosterConsumed);
            _purchasedSubscription = _eventBus.SubscribeAsDisposable<BoosterPurchasedEvent>(OnBoosterPurchased);

            if (_gameBoosterData != null)
            {
                _gameBoosterData.OnBoosterChange += OnBoosterChange;
            }

            // Initialize() có thể chạy trước khi CommandManager.Awake() kịp set Instance.
            if (_type == BoosterType.Undo)
            {
                SubscribeUndoAvailability();
            }
        }

        private void OnDestroy()
        {
            if (clickButton != null)
            {
                clickButton.ForEach(x => x.onClick.RemoveListener(OnButtonClick));
            }
            _quantitySubscription?.Dispose();
            _focusSubscription?.Dispose();
            _consumedSubscription?.Dispose();
            _purchasedSubscription?.Dispose();

            if (_gameBoosterData != null)
            {
                _gameBoosterData.OnBoosterChange -= OnBoosterChange;
            }

            if (_commandManager != null)
            {
                _commandManager.UndoStackChanged -= OnUndoStackChanged;
                _commandManager = null;
            }
        }

        private void OnBoosterChange()
        {
            if (_gameBoosterData == null) return;
            int quantity = _gameBoosterData.GetBoosterAmount(_type);
            if (quantity > 0)
            {
                _isFree = false;
            }
            UpdateVisuals(quantity, _levelUnlock, _isUnlocked, _isFree);
        }

        private void SubscribeUndoAvailability()
        {
            if (_commandManager != null) return;

            _commandManager = CommandManager.Instance;
            if (_commandManager == null) return;

            _commandManager.UndoStackChanged += OnUndoStackChanged;
            RefreshUndoAvailability();
        }

        private void OnUndoStackChanged(int undoCount)
        {
            RefreshUndoAvailability();
        }

        private void RefreshUndoAvailability()
        {
            _canUseUndo = _commandManager != null && _commandManager.CanUndo;

            undoBackground?.Apply(_canUseUndo);
            undoForeground?.Apply(_canUseUndo);

            if (unlockedMainIcon != null)
            {
                var iconSprite = _canUseUndo ? _iconEnabledSprite : _iconDisabledSprite;
                if (iconSprite != null) unlockedMainIcon.sprite = iconSprite;
            }
        }

        private void OnBoosterFocus(BoosterFocusEvent evt)
        {
            _isInputFocused = evt.Focused && evt.BoosterType == _type;
        }

        public void Initialize(BoosterType type, BoosterConfig config, int levelUnlock, int initialQuantity, bool isUnlocked, bool isFree)
        {
            _type = type;
            if (config != null)
            {
                if (lockedMainIcon != null && config.lockedIconSprite != null) lockedMainIcon.sprite = config.lockedIconSprite;
                if (unlockedMainIcon != null && config.unlockedIconSprite != null) unlockedMainIcon.sprite = config.unlockedIconSprite;

                _iconEnabledSprite = config.unlockedIconSprite;
                _iconDisabledSprite = config.lockedIconSprite;
            }
            
            _levelUnlock = levelUnlock;
            _isFree = isFree;

            UpdateVisuals(initialQuantity, levelUnlock, isUnlocked, isFree);

            if (_type == BoosterType.Undo)
            {
                SubscribeUndoAvailability();
            }
            
            _quantityPerPurchase = GameConfigAdapter.BoosterPerPurchase;
            _totalCoinCost = _quantityPerPurchase * BoosterPriceConfig.GetCoinPrice(_type);
            priceText.text = "<sprite=0>" + _totalCoinCost;
        }

        private void UpdateVisuals(int quantity, int levelUnlock, bool isUnlocked, bool isFree = false)
        {
            _quantity = quantity;
            _isUnlocked = isUnlocked;

            if (lockedGroup != null) lockedGroup.SetActive(!isUnlocked);
            if (unlockedGroup != null) unlockedGroup.SetActive(isUnlocked);

            if (!isUnlocked)
            {
                if (unlockedLevelText != null)
                {
                    // By default, set unlock level visual
                    unlockedLevelText.text = "LV. " + levelUnlock;
                }
            }
            else
            {
                if (numberText != null)
                {
                    numberText.text = quantity.ToString();
                    numberText.transform.parent.gameObject.SetActive(quantity > 0 && !isFree);
                }
                if (plusIcon != null)
                {
                    bool showPlus = quantity <= 0 && !isFree;
                    plusIcon.SetActive(showPlus);
                    if (showPlus) RefreshPlusContent();
                }

                if (freeTag != null)
                {
                    freeTag.SetActive(isFree);
                }
            }
        }

        private void OnButtonClick()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame)
            {
                return;
            }

            if (_gameStatusService.IsInputLocked && !_isInputFocused)
            {
                return;
            }

            if (!_isUnlocked)
            {
                _toast.Show("Booster will be unlocked at Lv. " + _levelUnlock);
                return;
            }

            if (_type == BoosterType.Undo && !_canUseUndo)
            {
                _toast.Show("Can not undo now!");
                return;
            }

            // Log SAU các cửa chặn (chưa mở khoá / đang khoá input) để ui_click chỉ đếm lần bấm
            // thật sự có tác dụng.
            BallSort.Analytics.GameScreenAnalytics.Click(BoosterElementId(_type));

            if (_isUnlocked && !_isFree && _quantity <= 0)
            {
                if (_gameAdsService.CanShowReward(AdPlacementIds.Of(ToRewardPlacement(_type))))
                {
                    OpenBuyPopup();
                }
                else
                {
                    BuyWithCoinAndUse();
                }
                return;
            }

            // Request to use booster via Event Bus instead of calling singleton directly
            _eventBus.Publish(new RequestUseBoosterEvent
            {
                type = _type,
                isFreeBooster =  _isFree,
                sourceRect = transform as RectTransform
            });
        }

        private static string BoosterElementId(BoosterType type) => type switch
        {
            BoosterType.Undo => VCGames.LiveOps.Analytics.Game.ElementId.BtnUseBoosterUndo,
            BoosterType.Shuffle => VCGames.LiveOps.Analytics.Game.ElementId.BtnUseBoosterShuffle,
            BoosterType.AddSlot => VCGames.LiveOps.Analytics.Game.ElementId.BtnUseBoosterAddSlot,
            BoosterType.RemoveColor => VCGames.LiveOps.Analytics.Game.ElementId.BtnUseBoosterRemoveColor,
            _ => "unknown",
        };

        private void OpenBuyPopup()
        {
            _gamePopup.Get<BuyBoosterPopup>()?.Setup(_type);
            _gamePopup.Show<BuyBoosterPopup>();
        }

        private void RefreshPlusContent()
        {
            bool canShowReward = _gameAdsService.CanShowReward(AdPlacementIds.Of(ToRewardPlacement(_type)));
            if (plusImage != null) plusImage.SetActive(canShowReward);
            if (priceText != null) priceText.transform.parent.gameObject.SetActive(!canShowReward);
        }

        private void BuyWithCoinAndUse()
        {
            if (!_gameCoinData.SpendCoin(_totalCoinCost, VCGames.LiveOps.Analytics.Game.Sink.BuyBooster))
            {
                PopupManager.Instance.Show<Games.Modules.Shop.MiniShopPopup>();
                return;
            }

            _eventBus.Publish(new BoosterPurchasedEvent
            {
                type = _type,
                quantity = _quantityPerPurchase,
                source = VCGames.LiveOps.Analytics.Game.Source.Coin
            });
            // No fly animation on direct buy: release the display-cache so quantity shows immediately.
            _eventBus.Publish(new BoosterFlyCompletedEvent { type = _type });
            _eventBus.Publish(new RequestUseBoosterEvent
            {
                type = _type,
                isFreeBooster = false,
                sourceRect = transform as RectTransform
            });
        }

        private static RewardPlacement ToRewardPlacement(BoosterType type) => type switch
        {
            BoosterType.Undo => RewardPlacement.BoosterUndo,
            BoosterType.Shuffle => RewardPlacement.BoosterShuffle,
            BoosterType.AddSlot => RewardPlacement.BoosterAddSlot,
            BoosterType.RemoveColor => RewardPlacement.BoosterRemoveColor,
            _ => RewardPlacement.BoosterUndo
        };

        private void OnQuantityChanged(BoosterQuantityChangedEvent evt)
        {
            if (evt.type == _type)
            {
                if (evt.quantity > 0)
                {
                    _isFree = false;
                }
                UpdateVisuals(evt.quantity, _levelUnlock, evt.unlocked, _isFree);
            }
        }

        private void OnBoosterConsumed(BoosterConsumedEvent evt)
        {
            if (evt.type == _type && _isFree)
            {
                _isFree = false;
                UpdateVisuals(_quantity, _levelUnlock, _isUnlocked, false);
            }
        }

        private void OnBoosterPurchased(BoosterPurchasedEvent evt)
        {
            if (evt.type == _type)
            {
                _isFree = false;
            }
        }
    }
}