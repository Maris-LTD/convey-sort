using BallSort.Adapter;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BallSort.GameFlow
{
    public class InGameManager : MonoBehaviour
    {
        [Inject] readonly IGamePopup _gamePopup;
        [Inject] private readonly IEventBus _eventBus;

        private int _currentLevelIndex;
        private MNV.LosePopup _losePopupInstance;
        private PlaySceneController _playSceneController;
        private ILevelTrackerManager _levelTrackerManager;
        
        public ILevelTrackerManager LevelTrackerManager => _levelTrackerManager;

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
            _levelTrackerManager = new LevelManagerAdapter();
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
            _eventBus.Publish(new GameLostEvent { ReasonIds = new () {"no_move"}});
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
            _gamePopup.Get<MNV.WinPopup.WinPopup>()?.Setup(_currentLevelIndex);

            _gamePopup.Show<MNV.WinPopup.WinPopup>();

            _levelTrackerManager?.OnLevelComplete(_currentLevelIndex);
        }
        
        private void HandleGameLostEvent(GameLostEvent evt)
        {
            _gamePopup.Get<MNV.LosePopup>()?.Init(evt.ReasonIds);

            _gamePopup.Show<MNV.LosePopup>();
        }
    }
}