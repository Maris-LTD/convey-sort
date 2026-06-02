using UnityEngine;

namespace VcGame.Gameplay.Services
{
    public class GameStatusService : MonoBehaviour
    {
        [SerializeField] private HolderManager holderManager;

        public event System.Action OnGameWon;
        public event System.Action OnGameLost;

        private bool _isGameOver;
        public bool IsGameOver => _isGameOver;

        private void Awake()
        {
            if (holderManager == null)
            {
                holderManager = FindFirstObjectByType<HolderManager>();
            }
        }

        private void Start()
        {
            if (holderManager != null)
            {
                holderManager.OnMoverReleasedFromHolder += HandleMoverReleased;
                holderManager.OnMoverArrivedInHolder += HandleMoverArrived;
                holderManager.OnLevelSetUp += ResetGameStatus;
            }
            
            MoverMovement.OnMoverArrival += HandleMoverArrival;
        }

        private void OnDestroy()
        {
            if (holderManager != null)
            {
                holderManager.OnMoverReleasedFromHolder -= HandleMoverReleased;
                holderManager.OnMoverArrivedInHolder -= HandleMoverArrived;
                holderManager.OnLevelSetUp -= ResetGameStatus;
            }

            MoverMovement.OnMoverArrival -= HandleMoverArrival;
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

        private void CheckGameStatus()
        {
            if (_isGameOver) return;
            if (holderManager == null) return;

            var holders = holderManager.Holders;
            int totalMoversCount = holderManager.TotalMoversCount;
            int maxMoversOnSplines = holderManager.MaxMoversOnSplines;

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
                var moversOnSplines = holderManager.GetMoversOnSplines();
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
