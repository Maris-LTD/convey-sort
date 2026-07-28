using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.AnimationSequencer;
using BallSort.GameData;
using BallSort.GameFlow;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using Electron.Eject;
using MNV;
using MNV.InGameSetting;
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
        [SerializeField] private AddSlotBoosterAnimation addSlotBoosterAnimation;
        [SerializeField] private RemoveColorBoosterAnimation removeColorBoosterAnimation;
        [SerializeField] private List<Transform> uiElements;

        [SerializeField] private GameObject normalFrame;
        [SerializeField] private GameObject hardFrame;
        [SerializeField] private GameObject superHardFrame;
        
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameNavigationService _gameNavigation;
        [Inject] private readonly ILevelTrackerManager _levelTrackerManager;
        [Inject] private readonly IGameStatusService _gameStatusService;

        private LoadingPopup _loadingPopup;
        private bool _isTutorialActive;
        private int _quickSpamLevel;
        
        private void Awake()
        {
            retryButton?.onClick.AddListener(HandleRetryButtonClick);
            settingButton?.onClick.AddListener(HandleSettingButton);
            _eventBus.Subscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Subscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
            _eventBus.Subscribe<PlayAddSlotBoosterAnimationEvent>(HandlePlayAddSlotBoosterAnimationEvent);
            _eventBus.Subscribe<PlayRemoveColorBoosterAnimationEvent>(HandlePlayRemoveColorBoosterAnimationEvent);
        }

        private void OnDestroy()
        {
            retryButton?.onClick.RemoveAllListeners();
            settingButton?.onClick.RemoveAllListeners();
            _eventBus.Unsubscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Unsubscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
            _eventBus.Unsubscribe<PlayAddSlotBoosterAnimationEvent>(HandlePlayAddSlotBoosterAnimationEvent);
            _eventBus.Unsubscribe<PlayRemoveColorBoosterAnimationEvent>(HandlePlayRemoveColorBoosterAnimationEvent);
        }

        public void Initialize()
        {
            if (boosterButtonContainer != null)
            {
                boosterButtonContainer.Initialize();
            }
            
            _quickSpamLevel = GameConfigAdapter.QuickSpamLevel;
        }

        public void SetUp(int level, bool notOpenUI = false)
        {
            levelText.text = $"Lv. {level}";
            uiCoin?.Refresh();
            if (!notOpenUI && !_isTutorialActive)
            {
                uiElements.ForEach(x => x.gameObject.SetActive(true));

                if (level > GameConfigAdapter.QuickSpamLevel)
                {
                    animationHelper.StartAnimation(1.5f);
                }
            }
            else
            {
                uiElements.ForEach(x => x.gameObject.SetActive(false));
            }
            
            var levelType = LevelLoader.LoadLevelType(_gameUserData.Level);
            normalFrame.gameObject.SetActive(levelType == LevelType.Normal);
            hardFrame.gameObject.SetActive(levelType == LevelType.Hard);
            superHardFrame.gameObject.SetActive(levelType == LevelType.SuperHard);

            if (levelType == LevelType.Hard || levelType == LevelType.SuperHard)
            {
                _gamePopup.Get<MNV.WarningPopup.WarningPopup>()?.Setup(levelType);
                _gamePopup.Show<MNV.WarningPopup.WarningPopup>();
            }
            
            settingButton.gameObject.SetActive(level > _quickSpamLevel);
        }

        private void HandleRetryButtonClick()
        {
            var retryPopup = _gamePopup.Get<RetryPopup>();

            if (retryPopup != null)
            {
                retryPopup.Initialize(() =>
                {
                    _eventBus.Publish(new GameRetryEvent());
                    _levelTrackerManager.OnLevelFailed(_gameUserData.Level, LevelLoader.LoadLevelType(_gameUserData.Level));
                });
            }

            _gamePopup.Show<RetryPopup>();
        }

        private void HandleHomeButtonClick()
        {
            var confirmFailPopup = _gamePopup.Get<ConfirmFailPopup>();
            if (confirmFailPopup != null)
            {
                var resourceIds = new List<string> { "heart" };
                var quantities = new Dictionary<string, int> { { "heart", 1 } };
                confirmFailPopup.Init(resourceIds, quantities, () => ShowLoadingWithCallback(HandleQuitToHome));
            }

            _gamePopup.Show<ConfirmFailPopup>();
        }

        private void HandleQuitToHome()
        {
            _levelTrackerManager.OnLevelFailed(_gameUserData.Level, LevelLoader.LoadLevelType(_gameUserData.Level));
            _gamePopup.Hide<ConfirmFailPopup>();
            _gameNavigation.QuitToHome();
        }

        private void ShowLoadingWithCallback(Action onLoadingComplete)
        {
            _loadingPopup = _gamePopup.Show<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(() => HandleLoadingPopupShowCompleted(onLoadingComplete));
                _loadingPopup.StartManualLoading();
            }
            else
            {
                onLoadingComplete?.Invoke();
            }
        }

        private void HandleLoadingPopupShowCompleted(Action onLoadingComplete)
        {
            onLoadingComplete?.Invoke();
            _loadingPopup.TweenProgress(1, 0.5f, () => _gamePopup.Hide<LoadingPopup>());
        }

        private void HandleTutorialStartedEvent(TutorialStartedEvent evt) { _isTutorialActive = true; }

        private void HandleTutorialCompletedEvent(TutorialCompletedEvent evt) { _isTutorialActive = false; }

        private void HandleSettingButton()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame || _gameStatusService.IsInputLocked)
            {
                return;
            }

            var inGameSettings = PopupManager.Instance.Get<InGameSettingsPopup>();
            if (inGameSettings != null)
            {
                inGameSettings.OnClickRetry = HandleRetryButtonClick;
                inGameSettings.OnClickHome = HandleHomeButtonClick;
            }

            PopupManager.Instance.Show<InGameSettingsPopup>();
        }

        private void HandlePlayAddSlotBoosterAnimationEvent(PlayAddSlotBoosterAnimationEvent evt)
        {
            if (addSlotBoosterAnimation != null)
            {
                addSlotBoosterAnimation.gameObject.SetActive(true);
                addSlotBoosterAnimation.Play(evt.FromRect, evt.OnComplete);
            }
            else
            {
                evt.OnComplete?.Invoke();
            }
        }

        private void HandlePlayRemoveColorBoosterAnimationEvent(PlayRemoveColorBoosterAnimationEvent evt)
        {
            if (removeColorBoosterAnimation != null)
            {
                removeColorBoosterAnimation.gameObject.SetActive(true);
                removeColorBoosterAnimation.Play(evt.FromRect, evt.OnComplete);
            }
            else
            {
                evt.OnComplete?.Invoke();
            }
        }
    }
}