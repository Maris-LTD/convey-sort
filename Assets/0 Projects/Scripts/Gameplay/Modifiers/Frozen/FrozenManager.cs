using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class FrozenGroup
    {
        public int groupId;
        public int remaining;
        public Action<int> OnFrozenRemainingUpdate;
        public Action OnFrozenMelted;
    }

    public class FrozenManager : MonoBehaviour
    {
        private static FrozenManager _instance;

        public static FrozenManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<FrozenManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("FrozenManager");
                        _instance = go.AddComponent<FrozenManager>();
                    }
                }
                return _instance;
            }
        }

        private readonly List<FrozenGroup> _frozenGroups = new();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
            GameplayEventBus.Unsubscribe<HolderCompletedEvent>(OnHolderCompleted);
        }

        public void Initialize()
        {
            _frozenGroups.Clear();
            GameplayEventBus.Unsubscribe<HolderCompletedEvent>(OnHolderCompleted);
            GameplayEventBus.Subscribe<HolderCompletedEvent>(OnHolderCompleted);
        }

        public FrozenGroup GetFrozen(int frozenGroup)
        {
            var tmp = _frozenGroups.FirstOrDefault(x => x.groupId == frozenGroup);
            if (tmp == null)
            {
                tmp = new FrozenGroup(){groupId = frozenGroup};
                _frozenGroups.Add(tmp);
            }
            
            return tmp;
        }

        private void OnHolderCompleted(HolderCompletedEvent message)
        {
            var groups = _frozenGroups.ToList();
            foreach (var frozenGroup in groups)
            {
                if (frozenGroup.remaining <= 0) continue;

                frozenGroup.remaining -= 1;
                frozenGroup.OnFrozenRemainingUpdate?.Invoke(frozenGroup.remaining);
                if (frozenGroup.remaining <= 0)
                {
                    frozenGroup.OnFrozenMelted?.Invoke();
                }
            }
        }
    }
}