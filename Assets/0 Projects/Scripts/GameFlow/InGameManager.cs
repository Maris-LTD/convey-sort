using System;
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
        
        public event Action OnGameWon;
        public event Action OnGameLost;

        private int _currentLevelIndex;
        private MNV.WinPopup.WinPopup _winPopupInstance;
        private MNV.LosePopup _losePopupInstance;
        private PlaySceneController _playSceneController;
        private ILevelTrackerManager _levelTrackerManager;
        
        public ILevelTrackerManager LevelTrackerManager => _levelTrackerManager;

        public void StartLevel(int levelIndex)
        {
            _currentLevelIndex = levelIndex;
            GameplayEventBus.Publish(new PlayLevelEvent { LevelIndex = levelIndex });
            _levelTrackerManager.OnLevelStart(levelIndex);
        }

        public int GetCurrentLevelIndex()
        {
            return _currentLevelIndex;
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
            GameplayEventBus.Subscribe<GameWonEvent>(HandleGameWonEvent);
            GameplayEventBus.Subscribe<GameLostEvent>(HandleGameLostEvent);
            GameplayEventBus.Subscribe<GameRetryEvent>(HandleGameRetryEvent);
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
            GameplayEventBus.Publish(new GameLostEvent { ReasonIds = new () {"no_move"}});
        }

        private void OnDestroy()
        {
            GameplayEventBus.Unsubscribe<GameWonEvent>(HandleGameWonEvent);
            GameplayEventBus.Unsubscribe<GameLostEvent>(HandleGameLostEvent);
            GameplayEventBus.Unsubscribe<GameRetryEvent>(HandleGameRetryEvent);
            
            if (_winPopupInstance != null)
            {
                _winPopupInstance.OnClaimAdsNext -= HandleWinPopupClaimAdsNext;
                _winPopupInstance.OnClaimDefaultNext -= HandleWinPopupClaimDefaultNext;
            }

            _losePopupInstance = null;
        }

        private void HandleGameRetryEvent(GameRetryEvent evt)
        {
            RetryLevel();
        }
        
        private void HandleGameWonEvent(GameWonEvent evt)
        {
            Debug.Log("[InGameManager] Level Won Flow started.");
            OnGameWon?.Invoke();

            _winPopupInstance = _gamePopup.Get<MNV.WinPopup.WinPopup>();
            if (_winPopupInstance != null)
            {
                _winPopupInstance.Setup(_currentLevelIndex);
                _winPopupInstance.SetPlaySceneController(_playSceneController);

                _winPopupInstance.OnClaimAdsNext -= HandleWinPopupClaimAdsNext;
                _winPopupInstance.OnClaimDefaultNext -= HandleWinPopupClaimDefaultNext;
                _winPopupInstance.OnClaimAdsNext += HandleWinPopupClaimAdsNext;
                _winPopupInstance.OnClaimDefaultNext += HandleWinPopupClaimDefaultNext;
            }

            _gamePopup.Show<MNV.WinPopup.WinPopup>();

            _levelTrackerManager?.OnLevelComplete(_currentLevelIndex);
        }

        private void HandleWinPopupClaimAdsNext()
        {
            
        }

        private void HandleWinPopupClaimDefaultNext()
        {
            // WinPopup handles loading popup and transition
        }

        private void HandleGameLostEvent(GameLostEvent evt)
        {
            Debug.Log("[InGameManager] Level Lost Flow started.");
            OnGameLost?.Invoke();

            _losePopupInstance = _gamePopup.Get<MNV.LosePopup>();
            if (_losePopupInstance != null)
            {
                _losePopupInstance.Init(evt.ReasonIds);
            }

            _gamePopup.Show<MNV.LosePopup>();
        }
    }
}