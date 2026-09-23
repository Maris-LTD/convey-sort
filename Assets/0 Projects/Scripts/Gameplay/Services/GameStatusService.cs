using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay.Services
{
    public enum GameStatus
    {
        InGame,
        GameWin,
        GameLose,
        GamePause
    }

    public class GameStatusService : MonoBehaviour, IGamePause, IGameStatusService
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IHolderService _holderManager;

        public event Action OnGameWon;
        public event Action OnGameLost;

        [SerializeField] private GameStatus currentStatus = GameStatus.InGame;
        [SerializeField] private float guaranteedWinTimeout = 8f;
        public GameStatus CurrentStatus => currentStatus;

        private readonly GuaranteedWinEvaluator _guaranteedWinEvaluator = new();
        private readonly GuaranteedWinLock _guaranteedWinLock = new();
        private readonly LoseConditionEvaluator _loseConditionEvaluator = new();

        public bool IsInputLocked { get; set; }

        private void Awake()
        {
            if (_holderManager == null)
            {
                Debug.LogWarning("[GameStatusService] holderManager is not assigned in the Inspector. It must be assigned or initialized.", this);
            }
        }

        private readonly List<IDisposable> _subscriptions = new();

        public void SetUp()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverViewReleasedEvent>(HandleMoverReleasedEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverViewArrivedInHolderEvent>(HandleMoverArrivedEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<LevelSetUpEvent>(HandleLevelSetUpEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<ContinueGameEvent>(HandleContinueGameEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(HandleMoverRemovedFromGameEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<HolderReleaseCompletedEvent>(HandleHolderReleaseCompletedEvent));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<HolderCompletedEvent>(HandleHolderCompletedEvent));
        }

        private void OnDestroy()
        {
            Clear();
        }
        private void HandleHolderCompletedEvent(HolderCompletedEvent evt)
        {
            CheckGameStatus();
        }
        public void Clear()
        {
            foreach (var sub in _subscriptions) sub.Dispose();
            _subscriptions.Clear();
        }
        
        public void ResetGameStatus()
        {
            currentStatus = GameStatus.InGame;
            IsInputLocked = false;
            _guaranteedWinLock.Reset();
        }

        private void Update()
        {
            if (!_guaranteedWinLock.Tick(Time.deltaTime)) return;

            IsInputLocked = false;
            _eventBus.Publish(new GuaranteedWinCancelledEvent());
            CheckGameStatus();
        }

        public void ContinueGame()
        {
            if (currentStatus != GameStatus.GameLose) return;
            currentStatus = GameStatus.InGame;
            int currentContinue = _holderManager != null ? _holderManager.ContinueCount : 0;
            _holderManager?.ApplyContinue();
            if (currentContinue >= 1)
            {
                _eventBus.Publish(new AddSlotRuntimeEvent { number = 2 });
            }
            CheckGameStatus();
        }

        public void PauseGame()
        {
            if (currentStatus == GameStatus.InGame)
            {
                currentStatus = GameStatus.GamePause;
            }
        }

        public void ResumeGame()
        {
            if (currentStatus == GameStatus.GamePause)
            {
                currentStatus = GameStatus.InGame;
                CheckGameStatus();
            }
        }

        void IGamePause.Pause() => PauseGame();
        void IGamePause.Resume() => ResumeGame();

        public int GetReleasingHoldersCount()
        {
            return _holderManager?.GetReleasingHoldersCount() ?? 0;
        }

        private void HandleMoverReleased()
        {
            CheckGameStatus();
        }

        private void HandleMoverArrived()
        {
            CheckGameStatus();
        }
        
        private void HandleMoverReleasedEvent(MoverViewReleasedEvent evt)
        {
            if (evt.Holder.IsReleasing) return;
            HandleMoverReleased();
        }

        private void HandleMoverArrivedEvent(MoverViewArrivedInHolderEvent evt)
        {
            HandleMoverArrived();
        }

        private void HandleLevelSetUpEvent(LevelSetUpEvent evt)
        {
            ResetGameStatus();
        }
        
        private void HandleContinueGameEvent(ContinueGameEvent evt)
        {
            ContinueGame();
        }

        private void HandleMoverRemovedFromGameEvent(MoverRemovedFromGameEvent evt)
        {
            CheckGameStatus();
        }

        private void HandleHolderReleaseCompletedEvent(HolderReleaseCompletedEvent evt)
        {
            CheckGameStatus();
        }
        private void CheckGameStatus()
        {
            if (currentStatus != GameStatus.InGame) return;
            if (_holderManager == null) return;

            var holders = _holderManager.Holders;
            int totalMoversCount = _holderManager.TotalMoversCount;
            int maxMoversOnSplines = _holderManager.MaxMoversOnSplines;

            // 1. Check Win Condition
            int currentOnSplines = _holderManager.GetActiveMoversOnSplinesCount();
            int activeMoversInHolders = totalMoversCount - currentOnSplines;

            if (!IsInputLocked && !_guaranteedWinLock.IsCancelled && currentOnSplines > 0 &&
                _guaranteedWinEvaluator.IsGuaranteedWin(_holderManager))
            {
                IsInputLocked = true;
                _guaranteedWinLock.Arm(guaranteedWinTimeout);
                _eventBus.Publish(new GuaranteedWinEvent());
            }

            if (activeMoversInHolders == totalMoversCount)
            {
                bool allFinished = true;
                foreach (var holder in holders)
                {
                    if (holder.IsReceiving)
                    {
                        allFinished = false;
                        break;
                    }
                    
                    if (!holder.IsCompleted && !holder.IsEmpty)
                    {
                        allFinished = false;
                        break;
                    }
                }

                if (allFinished)
                {
                    _guaranteedWinLock.Disarm();
                    currentStatus = GameStatus.GameWin;
                    Debug.Log("LEVEL WON! All holders are either completed or empty.");
                    OnGameWon?.Invoke();
                    _eventBus.Publish(new GameWonEvent());
                    return;
                }
            }

            // 2. Check Loss Condition
            if (!IsInputLocked && currentOnSplines >= maxMoversOnSplines &&
                !_loseConditionEvaluator.CanAnyMoverEnter(_holderManager))
            {
                SetGameLose();
            }
        }

        public void SetGameLose()
        {
            currentStatus = GameStatus.GameLose;
            Debug.Log("LEVEL LOST! Splines are full and no movers can enter any holder.");
            OnGameLost?.Invoke();
            _eventBus.Publish(new GameLostEvent()
            {
                ReasonIds = new () {"no_move"}
            });
        }
    }
}
