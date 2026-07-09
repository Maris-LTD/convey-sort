using BallSort.Adapter;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BallSort.GameFlow
{
    public class InGameManager : MonoBehaviour, IGameNavigationService, IEjectable
    {
        [Inject] readonly IGamePopup _gamePopup;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameStatusService  _gameStatusService;

        private int _currentLevelIndex;
        private MNV.LosePopup _losePopupInstance;
        private PlaySceneController _playSceneController;
        private readonly ILevelTrackerManager _levelTrackerManager = new LevelManagerAdapter();
        [SerializeField] private WinSequenceController winSequenceController;

        public void Register(IScope scope)
        {
            scope.Register<IGameNavigationService>(this);
            scope.Register<ILevelTrackerManager>(_levelTrackerManager);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameNavigationService>();
            scope.Unregister<ILevelTrackerManager>();
        }

        public void StartLevel(int levelIndex)
        {
            _currentLevelIndex = levelIndex;
            _eventBus.Publish(new PlayLevelEvent { LevelIndex = levelIndex });
            _levelTrackerManager.OnLevelStart(levelIndex);
        }

        public void QuitToHome()
        {
            _playSceneController?.GotoHome();
        }

        public void RetryLevel()
        {
            StartLevel(_currentLevelIndex);
        }

        public void LoadNextLevel()
        {
            var nextLevel = _currentLevelIndex + 1;
            _playSceneController?.GotoInGame(nextLevel);
        }

        private void Awake()
        {
            _playSceneController = GetComponent<PlaySceneController>() ?? FindFirstObjectByType<PlaySceneController>();
        }

        private void Start()
        {
            _eventBus.Subscribe<GameWonEvent>(HandleGameWonEvent);
            _eventBus.Subscribe<GameLostEvent>(HandleGameLostEvent);
            _eventBus.Subscribe<GameRetryEvent>(HandleGameRetryEvent);
        }

        private void Update()
        {
            #if UNITY_EDITOR
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                TestGameLost();
            }
            #endif
        }

        private void TestGameLost()
        {
            // _eventBus.Publish(new GameLostEvent { ReasonIds = new () {"no_move"}});
            _gameStatusService.SetGameLose();
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<GameWonEvent>(HandleGameWonEvent);
            _eventBus.Unsubscribe<GameLostEvent>(HandleGameLostEvent);
            _eventBus.Unsubscribe<GameRetryEvent>(HandleGameRetryEvent);
        }

        private void HandleGameRetryEvent(GameRetryEvent evt)
        {
            RetryLevel();
        }
        
        private void HandleGameWonEvent(GameWonEvent evt)
        {
            _levelTrackerManager?.OnLevelComplete(_currentLevelIndex);
            
            if (winSequenceController != null)
            {
                winSequenceController.StartSequence();
            }
            else
            {
                ShowWinPopup();
            }
        }

        public void ShowWinPopup()
        {
            if (_currentLevelIndex < GameConfigAdapter.QuickSpamLevel)
            {
                LoadNextLevel();
                return;
            }

            _gamePopup.Get<MNV.WinPopup.WinPopup>()?.Setup(_currentLevelIndex);
            _gamePopup.Show<MNV.WinPopup.WinPopup>();
        }
        
        private void HandleGameLostEvent(GameLostEvent evt)
        {
            _gamePopup.Get<MNV.LosePopup>()?.Init(evt.ReasonIds);

            _gamePopup.Show<MNV.LosePopup>();
        }
    }
}