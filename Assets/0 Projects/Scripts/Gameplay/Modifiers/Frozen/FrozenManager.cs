using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using MNV;

namespace BallSort.Gameplay
{
    public class FrozenGroup
    {
        public int groupId;
        public int remaining;
        public Action<int> OnFrozenRemainingUpdate;
        public Action OnFrozenMelted;
    }

    public class FrozenManager : IFrozenManager, IDisposable
    {
        [Inject] private readonly IGameAudio _gameAudio;
        
        private readonly List<FrozenGroup> _frozenGroups = new();
        private readonly IEventBus _eventBus;

        public FrozenManager(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void Initialize()
        {
            _frozenGroups.Clear();
            _eventBus.Unsubscribe<HolderCompletedEvent>(OnHolderCompleted);
            _eventBus.Subscribe<HolderCompletedEvent>(OnHolderCompleted);
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<HolderCompletedEvent>(OnHolderCompleted);
            _frozenGroups.Clear();
        }

        public FrozenGroup GetFrozen(int frozenGroup)
        {
            var tmp = _frozenGroups.FirstOrDefault(x => x.groupId == frozenGroup);
            if (tmp == null)
            {
                tmp = new FrozenGroup() { groupId = frozenGroup };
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
                else
                {
                    _gameAudio.Play(SfxId.Frozen1);
                }
            }
        }
    }
}