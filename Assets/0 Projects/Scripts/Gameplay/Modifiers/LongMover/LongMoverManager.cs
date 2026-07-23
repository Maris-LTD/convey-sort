using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay.Events;

namespace BallSort.Gameplay
{
    public class LongMoverManager : ILongMoverManager, IDisposable
    {
        private readonly List<LongMoverGroup> _groups = new();
        private readonly IEventBus _eventBus;
        private readonly IGameplayRegistry _registry;

        private IDisposable _arrivedSub;

        public LongMoverManager(IEventBus eventBus, IGameplayRegistry registry)
        {
            _eventBus = eventBus;
            _registry = registry;
        }

        public void Initialize()
        {
            _groups.Clear();
            _arrivedSub?.Dispose();
            _arrivedSub = _eventBus.SubscribeAsDisposable<MoverArrivedInHolderEvent>(OnMoverArrived);
        }

        public LongMoverGroup GetGroup(int groupId)
        {
            var group = _groups.FirstOrDefault(x => x.groupId == groupId);
            if (group == null)
            {
                group = new LongMoverGroup { groupId = groupId };
                _groups.Add(group);
            }

            return group;
        }

        // When the leader lands, place its follower into the reserved back slot in the SAME synchronous
        // dispatch, so no other mover can steal the slot (never-split) and reception stays atomic.
        private void OnMoverArrived(MoverArrivedInHolderEvent evt)
        {
            var mod = LongMoverReception.GetModifier(evt.Mover);
            if (mod == null || !mod.IsLeader) return;

            var follower = mod.Group?.Follower;
            var holder = evt.Holder;
            if (follower == null || holder == null) return;
            if (holder.Movers.Contains(follower)) return;

            int backSlot = evt.SlotIndex + holder.Width;
            if (backSlot < 0 || backSlot >= holder.Movers.Count) return;
            if (holder.Movers[backSlot] != null) return;

            // Stop the follower's own spline travel first; otherwise MovingSpline keeps overriding its
            // transform while the holder tweens it into the slot.
            var followerView = _registry?.GetMoverView(follower);
            if (followerView != null) followerView.movement.StopMoving();

            holder.ReceiveMover(follower, backSlot);
        }

        public void Dispose()
        {
            _arrivedSub?.Dispose();
            _arrivedSub = null;
            _groups.Clear();
        }
    }
}
