using System;
using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay.Services
{
    public class GameStatusService : MonoBehaviour
    {
        private HolderManager _holderManager;

        public event System.Action OnGameWon;
        public event System.Action OnGameLost;

        private bool _isGameOver;
        public bool IsGameOver => _isGameOver;

        public void Initialize(HolderManager holderManager)
        {
            this._holderManager = holderManager;
        }

        private void Awake()
        {
            if (_holderManager == null)
            {
                Debug.LogWarning("[GameStatusService] holderManager is not assigned in the Inspector. It must be assigned or initialized.", this);
            }
        }

        private readonly List<IDisposable> _subscriptions = new();

        private void Start()
        {
            _subscriptions.Add(GameplayEventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(HandleMoverReleasedEvent));
            _subscriptions.Add(GameplayEventBus.SubscribeAsDisposable<MoverArrivedInHolderEvent>(HandleMoverArrivedEvent));
            _subscriptions.Add(GameplayEventBus.SubscribeAsDisposable<LevelSetUpEvent>(HandleLevelSetUpEvent));
            _subscriptions.Add(GameplayEventBus.SubscribeAsDisposable<MoverArrivalEvent>(HandleMoverArrivalEvent));
        }

        private void OnDestroy()
        {
            foreach (var sub in _subscriptions) sub.Dispose();
            _subscriptions.Clear();
        }

        public void ResetGameStatus()
        {
            _isGameOver = false;
        }

        private void HandleMoverReleased()
        {
            CheckGameStatus();
        }

        private void HandleMoverArrived()
        {
            CheckGameStatus();
        }

        private void HandleMoverArrival(MoverMovement mover)
        {
            CheckGameStatus();
        }

        private void HandleMoverReleasedEvent(MoverReleasedFromHolderEvent evt)
        {
            HandleMoverReleased();
        }

        private void HandleMoverArrivedEvent(MoverArrivedInHolderEvent evt)
        {
            HandleMoverArrived();
        }

        private void HandleLevelSetUpEvent(LevelSetUpEvent evt)
        {
            ResetGameStatus();
        }

        private void HandleMoverArrivalEvent(MoverArrivalEvent evt)
        {
            HandleMoverArrival(evt.Movement);
        }

        private void CheckGameStatus()
        {
            if (_isGameOver) return;
            if (_holderManager == null) return;

            var holders = _holderManager.Holders;
            int totalMoversCount = _holderManager.TotalMoversCount;
            int maxMoversOnSplines = _holderManager.MaxMoversOnSplines;

            // 1. Check Win Condition
            int activeMoversInHolders = 0;
            foreach (var holder in holders)
            {
                foreach (var m in holder.Movers)
                {
                    if (m != null)
                    {
                        activeMoversInHolders++;
                    }
                }
            }

            if (activeMoversInHolders == totalMoversCount)
            {
                bool allFinished = true;
                foreach (var holder in holders)
                {
                    if (!holder.IsCompleted() && !holder.IsEmpty())
                    {
                        allFinished = false;
                        break;
                    }
                }

                if (allFinished)
                {
                    _isGameOver = true;
                    Debug.Log("LEVEL WON! All holders are either completed or empty.");
                    OnGameWon?.Invoke();
                    return;
                }
            }

            // 2. Check Loss Condition
            int currentOnSplines = totalMoversCount - activeMoversInHolders;
            if (currentOnSplines >= maxMoversOnSplines)
            {
                bool canEnter = false;
                var moversOnSplines = _holderManager.GetMoversOnSplines();
                foreach (var mover in moversOnSplines)
                {
                    foreach (var holder in holders)
                    {
                        if (holder.CanReceiveMover(mover, out _))
                        {
                            canEnter = true;
                            break;
                        }
                    }
                    if (canEnter) break;
                }

                if (!canEnter)
                {
                    _isGameOver = true;
                    Debug.Log("LEVEL LOST! Splines are full and no movers can enter any holder.");
                    OnGameLost?.Invoke();
                }
            }
        }
    }
}
