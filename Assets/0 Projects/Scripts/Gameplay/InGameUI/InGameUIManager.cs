using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.GameData;
using BallSort.GameFlow;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using BallSort.Global;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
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
        [SerializeField] private List<TMP_Text> levelText;
        [SerializeField] private Button settingButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private UICoin uiCoin;
        [SerializeField] private AddSlotBoosterAnimation addSlotBoosterAnimation;
        [SerializeField] private RemoveColorBoosterAnimation removeColorBoosterAnimation;
        [SerializeField] private List<Transform> uiElements;

        [SerializeField] private List<GameObject> normalFrame;
        [SerializeField] private List<GameObject> hardFrame;
        [SerializeField] private List<GameObject> superHardFrame;

        [SerializeField] private RectTransform bottom;
        [SerializeField] private RectTransform top;
        [SerializeField] private float slideDuration = 0.5f;
        [SerializeField] private float slideDelay = 1.5f;
        [SerializeField] private float continueShowDelay = 0f;
        [SerializeField] private float slidePadding = 50f;
        [SerializeField] private float hideDelay = 1f;
        [SerializeField] private Ease showEase = Ease.OutCubic;
        [SerializeField] private Ease hideEase = Ease.InCubic;

        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameNavigationService _gameNavigation;
        [Inject] private readonly ILevelTrackerManager _levelTrackerManager;
        [Inject] private readonly IGameStatusService _gameStatusService;
        [Inject] private readonly IGameAdsService _gameAdsService;

        private LoadingPopup _loadingPopup;
        private bool _isTutorialActive;
        private int _quickSpamLevel;
        private Sequence _slideSequence;
        private Vector2 _bottomShownPos;
        private Vector2 _topShownPos;
        private bool _shownPosCached;
        private bool _isUIShown;
        private bool _hiddenByGameOver;

        private void Awake()
        {
            CacheShownPositions();
            // Log ở listener chứ không trong HandleRetryButtonClick: hàm đó dùng chung với
            // InGameSettingsPopup.OnClickRetry (đã tự log), gắn vào trong sẽ ra hai btn_retry.
            retryButton?.onClick.AddListener(() =>
            {
                Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnRetry);
                HandleRetryButtonClick();
            });
            settingButton?.onClick.AddListener(HandleSettingButton);
            _eventBus.Subscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Subscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
            _eventBus.Subscribe<PlayAddSlotBoosterAnimationEvent>(HandlePlayAddSlotBoosterAnimationEvent);
            _eventBus.Subscribe<PlayRemoveColorBoosterAnimationEvent>(HandlePlayRemoveColorBoosterAnimationEvent);
            _eventBus.Subscribe<GameWonEvent>(HandleGameWonEvent);
            _eventBus.Subscribe<GameLostEvent>(HandleGameLostEvent);
            _eventBus.Subscribe<ContinueGameEvent>(HandleContinueGameEvent);
        }

        private void OnDestroy()
        {
            _slideSequence?.Kill();
            retryButton?.onClick.RemoveAllListeners();
            settingButton?.onClick.RemoveAllListeners();
            _eventBus.Unsubscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Unsubscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
            _eventBus.Unsubscribe<PlayAddSlotBoosterAnimationEvent>(HandlePlayAddSlotBoosterAnimationEvent);
            _eventBus.Unsubscribe<PlayRemoveColorBoosterAnimationEvent>(HandlePlayRemoveColorBoosterAnimationEvent);
            _eventBus.Unsubscribe<GameWonEvent>(HandleGameWonEvent);
            _eventBus.Unsubscribe<GameLostEvent>(HandleGameLostEvent);
            _eventBus.Unsubscribe<ContinueGameEvent>(HandleContinueGameEvent);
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
            levelText.ForEach(x => x.text = $"Lv. {level}");
            uiCoin?.Refresh();
            _hiddenByGameOver = false;
            if (!notOpenUI && !_isTutorialActive)
            {
                uiElements.ForEach(x => x.gameObject.SetActive(true));

                if (level > GameConfigAdapter.QuickSpamLevel)
                {
                    ShowUI(true);
                }
            }
            else
            {
                uiElements.ForEach(x => x.gameObject.SetActive(false));
                _isUIShown = false;
            }

            var levelType = LevelLoader.LoadLevelType(_gameUserData.Level);
            normalFrame.ForEach(x => x.gameObject.SetActive(levelType == LevelType.Normal));
            hardFrame.ForEach(x => x.gameObject.SetActive(levelType == LevelType.Hard));
            superHardFrame.ForEach(x => x.gameObject.SetActive(levelType == LevelType.SuperHard));

            if (levelType == LevelType.Hard || levelType == LevelType.SuperHard)
            {
                _gamePopup.Get<MNV.WarningPopup.WarningPopup>()?.Setup(levelType);
                _gamePopup.Show<MNV.WarningPopup.WarningPopup>();
            }
            
            settingButton.gameObject.SetActive(true);
        }

        public void ShowUI(bool withAnim)
        {
            ShowUI(withAnim, slideDelay);
        }

        public void ShowUI(bool withAnim, float delay)
        {
            CacheShownPositions();
            _slideSequence?.Kill();
            _isUIShown = true;

            if (!withAnim)
            {
                SetAnchoredPos(bottom, _bottomShownPos);
                SetAnchoredPos(top, _topShownPos);
                return;
            }

            SetAnchoredPos(bottom, GetHiddenPos(bottom, _bottomShownPos, -1f));
            SetAnchoredPos(top, GetHiddenPos(top, _topShownPos, 1f));

            _slideSequence = DOTween.Sequence();

            if (bottom != null)
            {
                _slideSequence.Insert(delay, bottom.DOAnchorPos(_bottomShownPos, slideDuration).SetEase(showEase));
            }

            if (top != null)
            {
                _slideSequence.Insert(delay, top.DOAnchorPos(_topShownPos, slideDuration).SetEase(showEase));
            }
        }

        public void HideUI(bool withAnim)
        {
            HideUI(withAnim, hideDelay);
        }

        public void HideUI(bool withAnim, float delay)
        {
            CacheShownPositions();
            _slideSequence?.Kill();
            _isUIShown = false;

            var bottomHidden = GetHiddenPos(bottom, _bottomShownPos, -1f);
            var topHidden = GetHiddenPos(top, _topShownPos, 1f);

            if (!withAnim)
            {
                SetAnchoredPos(bottom, bottomHidden);
                SetAnchoredPos(top, topHidden);
                return;
            }

            _slideSequence = DOTween.Sequence();

            if (bottom != null)
            {
                _slideSequence.Insert(delay, bottom.DOAnchorPos(bottomHidden, slideDuration).SetEase(hideEase));
            }

            if (top != null)
            {
                _slideSequence.Insert(delay, top.DOAnchorPos(topHidden, slideDuration).SetEase(hideEase));
            }
        }

        private void CacheShownPositions()
        {
            if (_shownPosCached)
            {
                return;
            }

            if (bottom != null)
            {
                _bottomShownPos = bottom.anchoredPosition;
            }

            if (top != null)
            {
                _topShownPos = top.anchoredPosition;
            }

            _shownPosCached = true;
        }

        private Vector2 GetHiddenPos(RectTransform rect, Vector2 shownPos, float direction)
        {
            if (rect == null)
            {
                return shownPos;
            }

            return shownPos + new Vector2(0f, direction * (rect.rect.height + slidePadding));
        }

        private static void SetAnchoredPos(RectTransform rect, Vector2 pos)
        {
            if (rect != null)
            {
                rect.anchoredPosition = pos;
            }
        }

        // KHÔNG log ui_click ở đây: hàm này vừa là handler của nút Retry trên HUD, vừa được
        // InGameSettingsPopup gọi lại qua OnClickRetry (nơi đã log rồi) — log cả hai chỗ thì một cú
        // bấm trong popup Settings ra hai btn_retry. Nút HUD log ở chỗ đăng ký listener.
        private void HandleRetryButtonClick()
        {
            var retryPopup = _gamePopup.Get<RetryPopup>();

            if (retryPopup != null)
            {
                retryPopup.Initialize(() =>
                {
                    // TRƯỚC GameRetryEvent: bàn cờ còn nguyên nên analytics chốt được progress thật
                    // của lượt bị bỏ. GameRetryEvent reset bàn ngay trong cùng lượt publish.
                    _eventBus.Publish(new TrackLevelRestartEvent { Level = _gameUserData.Level });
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
                confirmFailPopup.Init("Quit Level?","Quit",true, ShowQuitInterThenLoading);
            }

            _gamePopup.Show<ConfirmFailPopup>();
        }

        private void ShowQuitInterThenLoading()
        {
            _gameAdsService.TryShowInter(InterPlacement.QuitLevel, ShowQuitLoading, ShowQuitLoading);
        }

        private void ShowQuitLoading()
        {
            ShowLoadingWithCallback(HandleQuitToHome);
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

        private void HandleGameWonEvent(GameWonEvent evt)
        {
            if (!_isUIShown)
            {
                return;
            }

            HideUI(true);
        }

        private void HandleGameLostEvent(GameLostEvent evt)
        {
            if (!_isUIShown)
            {
                return;
            }

            HideUI(true);
            _hiddenByGameOver = true;
        }

        private void HandleContinueGameEvent(ContinueGameEvent evt)
        {
            if (!_hiddenByGameOver)
            {
                return;
            }

            _hiddenByGameOver = false;
            ShowUI(true, continueShowDelay);
        }

        private void HandleTutorialStartedEvent(TutorialStartedEvent evt) { _isTutorialActive = true; }

        private void HandleTutorialCompletedEvent(TutorialCompletedEvent evt) { _isTutorialActive = false; }

        private void HandleSettingButton()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame || _gameStatusService.IsInputLocked)
            {
                return;
            }

            Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnSettings);

            var inGameSettings = PopupManager.Instance.Get<InGameSettingsPopup>();
            if (inGameSettings != null)
            {
                inGameSettings.OnClickRetry = HandleRetryButtonClick;
                inGameSettings.OnClickHome = HandleHomeButtonClick;
                inGameSettings.SetQuickSpamLayout(AppBuildVariant.QuickSpamUiGateEnabled &&
                                                  _gameUserData.Level <= _quickSpamLevel);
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