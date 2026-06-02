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

        public List<Holder> Holders => _holders;

        private void OnDestroy()
        {
            ClearAndDisposeHolders();
        }

        public event System.Action OnMoverReleasedFromHolder;
        public event System.Action OnMoverArrivedInHolder;
        public event System.Action OnLevelSetUp;

        private int _totalMoversCount;
        
        public int MaxMoversOnSplines { get; private set; }
        public int TotalMoversCount => _totalMoversCount;

        private readonly List<Mover> _allMovers = new();

        public void SetUp(LevelData levelData)
        {
            ClearAndDisposeHolders();
            _views.Clear();
            _allMovers.Clear();
            _totalMoversCount = 0;

            if (levelData == null) return;

            MaxMoversOnSplines = levelData.lightData.number;

            foreach (var data in levelData.holders)
            {
                var holder = GetHolder(data);
                _holders.Add(holder);

                holder.GetAllowedReleaseCount = () => MaxMoversOnSplines - GetActiveMoversOnSplinesCount();
                holder.OnMoverReleased += HandleHolderMoverReleased;
                holder.OnMoverReceived += HandleHolderMoverReceived;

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

            OnLevelSetUp?.Invoke();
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

        private void ClearAndDisposeHolders()
        {
            foreach (var holder in _holders)
            {
                holder.GetAllowedReleaseCount = null;
                holder.OnMoverReleased -= HandleHolderMoverReleased;
                holder.OnMoverReceived -= HandleHolderMoverReceived;
                holder.Dispose();
            }
            _holders.Clear();
        }

        private void HandleHolderMoverReleased(int index, float delay)
        {
            OnMoverReleasedFromHolder?.Invoke();
        }

        private void HandleHolderMoverReceived(int index, Mover mover)
        {
            OnMoverArrivedInHolder?.Invoke();
        }
    }
}