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
        private bool _isGameWon;

        public void SetUp(List<HolderData> holdersData)
        {
            _holders.Clear();
            _views.Clear();
            _totalMoversCount = 0;
            _isGameWon = false;
            
            foreach (var data in holdersData)
            {
                var holder = GetHolder(data);
                _holders.Add(holder);

                foreach (var mover in holder.Movers)
                {
                    if (mover != null)
                    {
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

        public void CheckWinCondition()
        {
            if (_isGameWon) return;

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

            if (activeMoversInHolders != _totalMoversCount)
            {
                return;
            }

            foreach (var holder in _holders)
            {
                if (!holder.IsCompleted() && !holder.IsEmpty())
                {
                    return;
                }
            }

            _isGameWon = true;
            Debug.Log("LEVEL WON! All holders are either completed or empty.");
        }
    }
}