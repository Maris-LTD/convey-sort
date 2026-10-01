using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay.Events;
using Games.Core.Events;

namespace BallSort.Gameplay
{
    public class ChainedMoverManager : IChainedMoverManager, IDisposable
    {
        private readonly List<ChainedGroup> _groups = new();
        private readonly IEventBus _eventBus;

        private IDisposable _releasedSub;
        private IDisposable _removedSub;

        public ChainedMoverManager(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void Initialize()
        {
            _groups.Clear();

            _releasedSub?.Dispose();
            _removedSub?.Dispose();

            // Hai đường duy nhất khiến một ball rời Park: tap out và Remove Color. Cả hai đều đứt dây
            // quanh mắt xích của nó, và dây không bao giờ nối lại.
            _releasedSub = _eventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(OnMoverReleased);
            _removedSub = _eventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(OnMoverRemoved);
        }

        public ChainedGroup GetGroup(int groupId)
        {
            var group = _groups.FirstOrDefault(x => x.groupId == groupId);
            if (group == null)
            {
                group = new ChainedGroup { groupId = groupId };
                _groups.Add(group);
            }

            return group;
        }

        private void OnMoverReleased(MoverReleasedFromHolderEvent evt) => BreakAround(evt.Mover);

        private void OnMoverRemoved(MoverRemovedFromGameEvent evt) => BreakAround(evt.Mover);

        private static void BreakAround(Mover mover)
        {
            var modifier = ChainedRelease.GetModifier(mover);
            modifier?.Group?.BreakLinksAt(modifier.Order);
        }

        public void Dispose()
        {
            _releasedSub?.Dispose();
            _releasedSub = null;
            _removedSub?.Dispose();
            _removedSub = null;
            _groups.Clear();
        }
    }
}
