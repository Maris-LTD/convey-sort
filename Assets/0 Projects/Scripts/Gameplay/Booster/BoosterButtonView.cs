using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VcGame.Gameplay.Events;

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

        public void Initialize(BoosterType type, BoosterConfig config)
        {
            _type = type;
            
            if (config != null)
            {
                if (lockedMainIcon != null) lockedMainIcon.sprite = config.lockedIconSprite;
                if (unlockedMainIcon != null) unlockedMainIcon.sprite = config.unlockedIconSprite;
                if (unlockedBg != null) unlockedBg.sprite = config.bgUnlockedSprite;
                if (lockedBg != null) lockedBg.sprite = config.bgLockSprite;
            }

            RefreshView();
        }

        public void RefreshView()
        {
            var inventory = BoosterManager.Instance.Inventory;
            if (inventory == null) return;

            bool isUnlocked = inventory.IsUnlocked(_type);
            int quantity = inventory.GetQuantity(_type);

            if (lockedGroup != null) lockedGroup.SetActive(!isUnlocked);
            if (unlockedGroup != null) unlockedGroup.SetActive(isUnlocked);

            if (!isUnlocked)
            {
                if (unlockedLevelText != null)
                {
                    int unlockLevel = inventory.GetUnlockLevel(_type);
                    unlockedLevelText.text = $"Lv.{unlockLevel}";
                }
            }
            else
            {
                if (numberText != null)
                {
                    numberText.text = quantity.ToString();
                    numberText.gameObject.SetActive(quantity > 0);
                }
                if (plusIcon != null)
                {
                    plusIcon.SetActive(quantity <= 0);
                }
            }
        }

        private void OnButtonClick()
        {
            BoosterManager.Instance.UseBooster(_type);
        }

        private void OnQuantityChanged(BoosterQuantityChangedEvent evt)
        {
            if (evt.type == _type)
            {
                RefreshView();
            }
        }
    }
}