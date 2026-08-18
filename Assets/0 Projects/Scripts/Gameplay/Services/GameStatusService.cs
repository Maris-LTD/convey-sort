using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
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
        public GameStatus CurrentStatus => currentStatus;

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
            // Park có thể hoàn thành mà không có ball nào ra/vào (nắp Hidden mở đúng màu sau shuffle): những
            // event ball ở trên sẽ không bao giờ bắn nữa nên win phải được xét lại ngay tại đây.
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<HolderCompletedEvent>(HandleHolderCompletedEvent));
        }

        private void OnDestroy()
        {
            Clear();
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

        private void HandleHolderCompletedEvent(HolderCompletedEvent evt)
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

            if (!IsInputLocked && currentOnSplines > 0 && IsGuaranteedWin(holders))
            {
                IsInputLocked = true;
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
                    currentStatus = GameStatus.GameWin;
                    Debug.Log("LEVEL WON! All holders are either completed or empty.");
                    OnGameWon?.Invoke();
                    _eventBus.Publish(new GameWonEvent());
                    return;
                }
            }

            // 2. Check Loss Condition
            if (!IsInputLocked && currentOnSplines >= maxMoversOnSplines)
            {
                bool canEnter = false;
                var moversOnSplines = _holderManager.GetMoversOnSplines();
                foreach (var mover in moversOnSplines)
                {
                    foreach (var holder in holders)
                    {
                        if (holder.CanReceiveMoverByLogic(mover, out _))
                        {
                            canEnter = true;
                            break;
                        }

                        if (holder.IsReleasing)
                        {
                            canEnter = true;
                            break;
                        }
                    }
                    if (canEnter) break;
                }

                if (!canEnter)
                {
                    SetGameLose();
                }
            }
        }

        // Forced-win: every holder is completed/empty except at most one still-filling
        // holder that already holds a single color. Remaining movers are in flight and
        // can only settle correctly, so no more player input is needed.
        private bool IsGuaranteedWin(IReadOnlyList<Holder> holders)
        {
            int unfinished = 0;
            foreach (var holder in holders)
            {
                if (holder.IsReceiving) return false;
                if (holder.IsCompleted || holder.IsEmpty) continue;

                unfinished++;
                if (unfinished > 1) return false;
                if (!holder.IsSingleColor) return false;
            }

            return true;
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
