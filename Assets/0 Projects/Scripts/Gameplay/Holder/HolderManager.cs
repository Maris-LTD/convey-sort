using System.Collections.Generic;
using UnityEngine;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class HolderManager : MonoBehaviour
    {
        [SerializeField] private HolderView holderPrefab;

        private readonly List<Holder> _holders = new();
        private readonly List<HolderView> _views = new();

        public static HolderManager Instance { get; private set; }
        public List<Holder> Holders => _holders;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private int _totalMoversCount;
        private bool _isGameOver;
        
        public int MaxMoversOnSplines { get; private set; }
        public bool IsGameOver => _isGameOver;

        private readonly List<Mover> _allMovers = new();

        public void SetUp(LevelData levelData)
        {
            _holders.Clear();
            _views.Clear();
            _allMovers.Clear();
            _totalMoversCount = 0;
            _isGameOver = false;

            if (levelData == null) return;

            MaxMoversOnSplines = levelData.lightData.number;

            foreach (var data in levelData.holders)
            {
                var holder = GetHolder(data);
                _holders.Add(holder);

                foreach (var mover in holder.Movers)
                {
                    if (mover != null)
                    {
                        _allMovers.Add(mover);
                        _totalMoversCount++;
                    }
                }

                var view = GetHolderView();
                view.Bind(holder);
                _views.Add(view);
            }

            foreach (var holder in _holders)
            {
                holder.StartLevel();
            }
        }

        private Holder GetHolder(HolderData data)
        {
            return new Holder(data);
        }

        private HolderView GetHolderView()
        {
            return Instantiate(holderPrefab, transform);
        }

        public int GetActiveMoversOnSplinesCount()
        {
            int activeMoversInHolders = 0;
            foreach (var holder in _holders)
            {
                foreach (var m in holder.Movers)
                {
                    if (m != null)
                    {
                        activeMoversInHolders++;
                    }
                }
            }
            return _totalMoversCount - activeMoversInHolders;
        }

        public List<Mover> GetMoversOnSplines()
        {
            List<Mover> onSplines = new List<Mover>();
            foreach (var mover in _allMovers)
            {
                if (!IsMoverInAnyHolder(mover))
                {
                    onSplines.Add(mover);
                }
            }
            return onSplines;
        }

        private bool IsMoverInAnyHolder(Mover mover)
        {
            foreach (var holder in _holders)
            {
                if (holder.Movers.Contains(mover))
                {
                    return true;
                }
            }
            return false;
        }

        public void CheckGameStatus()
        {
            if (_isGameOver) return;

            // 1. Check Win Condition
            int activeMoversInHolders = 0;
            foreach (var holder in _holders)
            {
                foreach (var m in holder.Movers)
                {
                    if (m != null)
                    {
                        activeMoversInHolders++;
                    }
                }
            }

            if (activeMoversInHolders == _totalMoversCount)
            {
                bool allFinished = true;
                foreach (var holder in _holders)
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
                    return;
                }
            }

            // 2. Check Loss Condition
            int currentOnSplines = _totalMoversCount - activeMoversInHolders;
            if (currentOnSplines >= MaxMoversOnSplines)
            {
                bool canEnter = false;
                var moversOnSplines = GetMoversOnSplines();
                foreach (var mover in moversOnSplines)
                {
                    foreach (var holder in _holders)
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
                }
            }
        }
    }
}