using System;
using UnityEngine;
using VcGame.Adapter;
using VcGame.Gameplay.Events;

namespace VcGame.GameFlow
{
    public class InGameManager : MonoBehaviour
    {
        public event Action OnGameWon;
        public event Action OnGameLost;
        public event Action<int> OnLoadNextLevel;

        private int _currentLevelIndex;
        private MNV.WinPopup.WinPopup _winPopupInstance;
        private ILevelTrackerManager _levelTrackerManager;
        
        public void StartLevel(int levelIndex)
        {
            _currentLevelIndex = levelIndex;
            GameplayEventBus.Publish(new PlayLevelEvent { LevelIndex = levelIndex });
            _levelTrackerManager.OnLevelStart(levelIndex);
        }

        private void Start()
        {
            GameplayEventBus.Subscribe<GameWonEvent>(HandleGameWonEvent);
            GameplayEventBus.Subscribe<GameLostEvent>(HandleGameLostEvent);

            _levelTrackerManager = new LevelManagerAdapter();
        }

        private void OnDestroy()
        {
            GameplayEventBus.Unsubscribe<GameWonEvent>(HandleGameWonEvent);
            GameplayEventBus.Unsubscribe<GameLostEvent>(HandleGameLostEvent);

            if (_winPopupInstance != null)
            {
                _winPopupInstance.OnClaimAdsNext -= HandleWinPopupClaimAdsNext;
                _winPopupInstance.OnClaimDefaultNext -= HandleWinPopupClaimDefaultNext;
            }
        }
        
        private void HandleGameWonEvent(GameWonEvent evt)
        {
            Debug.Log("[InGameManager] Level Won Flow started.");
            OnGameWon?.Invoke();

            // 1. Get instance first (creates if not cached) — does NOT call Show()
            _winPopupInstance = MNV.PopupManager.Instance.Get<MNV.WinPopup.WinPopup>();
            if (_winPopupInstance != null)
            {
                // 2. Setup BEFORE Show — so Initialize() runs with correct level
                _winPopupInstance.Setup(_currentLevelIndex);

                _winPopupInstance.OnClaimAdsNext -= HandleWinPopupClaimAdsNext;
                _winPopupInstance.OnClaimDefaultNext -= HandleWinPopupClaimDefaultNext;
                _winPopupInstance.OnClaimAdsNext += HandleWinPopupClaimAdsNext;
                _winPopupInstance.OnClaimDefaultNext += HandleWinPopupClaimDefaultNext;
            }

            // 3. Now Show — Refresh() → StartManually() has data ready
            MNV.PopupManager.Instance.Show<MNV.WinPopup.WinPopup>();
            
            _levelTrackerManager?.OnLevelComplete(_currentLevelIndex);
        }

        private void HandleWinPopupClaimAdsNext()
        {
            LoadNextLevel();
        }

        private void HandleWinPopupClaimDefaultNext()
        {
            LoadNextLevel();
        }
        
        private void LoadNextLevel()
        {
            var nextLevel = _currentLevelIndex + 1;
            OnLoadNextLevel?.Invoke(nextLevel);
        }

        private void HandleGameLostEvent(GameLostEvent evt)
        {
            Debug.Log("[InGameManager] Level Lost Flow started.");
            OnGameLost?.Invoke();
        }
    }
}