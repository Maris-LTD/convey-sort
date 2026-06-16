using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VcGame.Gameplay.Events;
using VcGame.Gameplay.Services;

namespace VcGame.Gameplay
{
    public class InGameUIManager : MonoBehaviour
    {
        [SerializeField] private BoosterButtonContainer boosterButtonContainer;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Button settingButton;
        [SerializeField] private Button retryButton;

        private void Awake()
        {
            retryButton.onClick.AddListener(HandleRetryButtonClick);
        }

        private void OnDisable()
        {
            retryButton.onClick.RemoveAllListeners();
        }

        public void Initialize(BoosterManager boosterManager, IBoosterInventory boosterInventory, GameStatusService gameStatusService)
        {
            if (boosterButtonContainer != null)
            {
                boosterButtonContainer.Initialize(boosterManager, boosterInventory, gameStatusService);
            }
        }

        public void SetUp(int level)
        {
            levelText.text = $"Level {level}";
        }

        private void HandleRetryButtonClick()
        {
            var retryPopup = PopupManager.Instance.Get<RetryPopup>();

            if (retryPopup != null)
            {
                retryPopup.Initialize(() =>
                {
                    GameplayEventBus.Publish(new GameRetryEvent());
                });
            }
            
            PopupManager.Instance.Show<RetryPopup>();
        }
    }
}