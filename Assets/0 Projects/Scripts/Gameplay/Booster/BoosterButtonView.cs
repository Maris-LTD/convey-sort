using System;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private GameObject freeTag;

        [Header("Refs")]
        [SerializeField] private Button clickButton;
        
        private BoosterType _type;
        private IDisposable _quantitySubscription;
        private int _levelUnlock;
        private bool _isFree;
        private bool _isUnlocked;
        private int _quantity;

        [Inject] private readonly IGameStatusService _gameStatusService;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGamePopup _gamePopup;
        
        private void Awake()
        {
            if (clickButton != null)
            {
                clickButton.onClick.AddListener(OnButtonClick);
            }
        }

        private void Start()
        {
            _quantitySubscription = _eventBus.SubscribeAsDisposable<BoosterQuantityChangedEvent>(OnQuantityChanged);
        }

        private void OnDestroy()
        {
            if (clickButton != null)
            {
                clickButton.onClick.RemoveListener(OnButtonClick);
            }
            _quantitySubscription?.Dispose();
        }

        public void Initialize(BoosterType type, BoosterConfig config, int levelUnlock, int initialQuantity, bool isUnlocked, bool isFree)
        {
            _type = type;
            if (config != null)
            {
                if (lockedMainIcon != null) lockedMainIcon.sprite = config.lockedIconSprite;
                if (unlockedMainIcon != null) unlockedMainIcon.sprite = config.unlockedIconSprite;
                if (unlockedBg != null) unlockedBg.sprite = config.bgUnlockedSprite;
                if (lockedBg != null) lockedBg.sprite = config.bgLockSprite;
            }
            
            _levelUnlock = levelUnlock;
            _isFree = isFree;

            UpdateVisuals(initialQuantity, levelUnlock, isUnlocked, isFree);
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
                    unlockedLevelText.text = "Lvl " + levelUnlock;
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
                    plusIcon.SetActive(quantity <= 0 && !isFree);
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

            if (_isUnlocked && !_isFree && _quantity <= 0)
            {
                OpenBuyPopup();
                return;
            }

            // Request to use booster via Event Bus instead of calling singleton directly
            _eventBus.Publish(new RequestUseBoosterEvent
            {
                type = _type,
                isFreeBooster =  _isFree
            });
        }

        private void OpenBuyPopup()
        {
            _gamePopup.Get<BuyBoosterPopup>()?.Setup(_type);
            _gamePopup.Show<BuyBoosterPopup>();
        }

        private void OnQuantityChanged(BoosterQuantityChangedEvent evt)
        {
            if (evt.type == _type)
            {
                _isFree = false;
                UpdateVisuals(evt.quantity, _levelUnlock, evt.unlocked, _isFree);
            }
        }
    }
}