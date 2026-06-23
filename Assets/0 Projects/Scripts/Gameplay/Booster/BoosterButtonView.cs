using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VcGame.Gameplay.Events;
using VcGame.Gameplay.Services;

namespace VcGame.Gameplay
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

        [Header("Refs")]
        [SerializeField] private Button clickButton;
        
        private BoosterType _type;
        private IDisposable _quantitySubscription;
        private IGameStatusService _gameStatusService;
        private int _levelUnlock;

        private void Awake()
        {
            if (clickButton != null)
            {
                clickButton.onClick.AddListener(OnButtonClick);
            }
        }

        private void Start()
        {
            _quantitySubscription = GameplayEventBus.SubscribeAsDisposable<BoosterQuantityChangedEvent>(OnQuantityChanged);
        }

        private void OnDestroy()
        {
            if (clickButton != null)
            {
                clickButton.onClick.RemoveListener(OnButtonClick);
            }
            _quantitySubscription?.Dispose();
        }

        public void Initialize(BoosterType type, BoosterConfig config, int levelUnlock, int initialQuantity, bool isUnlocked, IGameStatusService gameStatusService)
        {
            _type = type;
            _gameStatusService = gameStatusService;
            if (config != null)
            {
                if (lockedMainIcon != null) lockedMainIcon.sprite = config.lockedIconSprite;
                if (unlockedMainIcon != null) unlockedMainIcon.sprite = config.unlockedIconSprite;
                if (unlockedBg != null) unlockedBg.sprite = config.bgUnlockedSprite;
                if (lockedBg != null) lockedBg.sprite = config.bgLockSprite;
            }
            
            _levelUnlock = levelUnlock;

            UpdateVisuals(initialQuantity, levelUnlock, isUnlocked);
        }

        private void UpdateVisuals(int quantity, int levelUnlock, bool isUnlocked)
        {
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
                    numberText.transform.parent.gameObject.SetActive(quantity > 0);
                }
                if (plusIcon != null)
                {
                    plusIcon.SetActive(quantity <= 0);
                }
            }
        }

        private void OnButtonClick()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame)
            {
                return;
            }
            // Request to use booster via Event Bus instead of calling singleton directly
            GameplayEventBus.Publish(new RequestUseBoosterEvent { type = _type });
        }

        private void OnQuantityChanged(BoosterQuantityChangedEvent evt)
        {
            if (evt.type == _type)
            {
                UpdateVisuals(evt.quantity, _levelUnlock, evt.unlocked);
            }
        }
    }
}