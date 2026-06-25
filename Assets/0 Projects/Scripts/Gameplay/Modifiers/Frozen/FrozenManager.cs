using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Common.Singleton;
using BallSort.Gameplay.Events;

namespace BallSort.Gameplay
{
    public class FrozenGroup
    {
        public int groupId;
        public int remaining;
        public Action<int> OnFrozenRemainingUpdate;
        public Action OnFrozenMelted;
    }

    public class FrozenManager : MonoBehaviourSingleton<FrozenManager>
    {
        private readonly List<FrozenGroup> _frozenGroups = new();
        
        protected override void OnDestroy()
        {
            base.OnDestroy();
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