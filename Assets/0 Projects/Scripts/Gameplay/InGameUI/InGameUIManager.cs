using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VcGame.AnimationSequencer;
using VcGame.GameFlow;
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
        [SerializeField] private UICoin uiCoin;
        [SerializeField] private AnimationHelper animationHelper;
        
        private ILevelTrackerManager _levelTrackerManager;

        private void Awake()
        {
            retryButton.onClick.AddListener(HandleRetryButtonClick);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveAllListeners();
        }

        public void Initialize(BoosterManager boosterManager, IBoosterInventory boosterInventory, GameStatusService gameStatusService)
        {
            _levelTrackerManager = Object.FindAnyObjectByType<InGameManager>().LevelTrackerManager;
            if (boosterButtonContainer != null)
            {
                boosterButtonContainer.Initialize(boosterManager, boosterInventory, gameStatusService);
            }
        }

        public void SetUp(int level)
        {
            levelText.text = $"Level {level}";
            uiCoin.Refresh();
            animationHelper.StartAnimation(1.5f);
        }

        private void HandleRetryButtonClick()
        {
            var retryPopup = PopupManager.Instance.Get<RetryPopup>();

            if (retryPopup != null)
            {
                retryPopup.Initialize(() =>
                { 
                    GameplayEventBus.Publish(new GameRetryEvent());
                    _levelTrackerManager.OnLevelFailed(UserData.Level);
                });
            }
            
            PopupManager.Instance.Show<RetryPopup>();
        }
    }
}