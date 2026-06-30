using System.Collections.Generic;
using BallSort.AnimationSequencer;
using BallSort.GameFlow;
using BallSort.Gameplay.Events;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class InGameUIManager : MonoBehaviour
    {
        [SerializeField] private BoosterButtonContainer boosterButtonContainer;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Button settingButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private UICoin uiCoin;
        [SerializeField] private AnimationHelper animationHelper;
        [SerializeField] private List<Transform> uiElements;

        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IEventBus _eventBus;
        
        private ILevelTrackerManager _levelTrackerManager;
        private bool _isTutorialActive;

        private void Awake()
        {
            retryButton?.onClick.AddListener(HandleRetryButtonClick);
            _eventBus.Subscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Subscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
        }

        private void OnDestroy()
        {
            retryButton?.onClick.RemoveAllListeners();
            _eventBus.Unsubscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Unsubscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
        }

        public void Initialize()
        {
            _levelTrackerManager = Object.FindAnyObjectByType<InGameManager>().LevelTrackerManager;
            if (boosterButtonContainer != null)
            {
                boosterButtonContainer.Initialize();
            }
        }

        public void SetUp(int level, bool notOpenUI = false)
        {
            levelText.text = $"Lv. {level}";
            uiCoin?.Refresh();
            if (!notOpenUI && !_isTutorialActive)
            {
                uiElements.ForEach(x => x.gameObject.SetActive(true));
                animationHelper.StartAnimation(1.5f);
            }
            else
            {
                uiElements.ForEach(x => x.gameObject.SetActive(false));
            }
        }

        private void HandleRetryButtonClick()
        {
            var retryPopup = _gamePopup.Get<RetryPopup>();

            if (retryPopup != null)
            {
                retryPopup.Initialize(() =>
                {
                    _eventBus.Publish(new GameRetryEvent());
                    _levelTrackerManager.OnLevelFailed(_gameUserData.Level);
                });
            }

            _gamePopup.Show<RetryPopup>();
        }

        private void HandleTutorialStartedEvent(TutorialStartedEvent evt)
        {
            _isTutorialActive = true;
        }

        private void HandleTutorialCompletedEvent(TutorialCompletedEvent evt)
        {
            _isTutorialActive = false;
        }
    }
}