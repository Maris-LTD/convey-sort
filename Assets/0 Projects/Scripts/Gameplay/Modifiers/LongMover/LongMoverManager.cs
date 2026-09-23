using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay.Events;
using Games.Core.Events;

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

        // Relative to targetHolder: a pair parked in ANOTHER holder, queued in a tunnel or riding a spline all
        // still have to land here eventually, so every one of them needs a column kept open. Only pairs already
        // seated in targetHolder are settled.
        public int CountPendingPairs(int colorMatchId, Holder targetHolder)
        {
            int count = 0;

            for (int i = 0; i < _groups.Count; i++)
            {
                var group = _groups[i];
                if (group == null || !group.IsComplete) continue;

                var leader = group.Leader;
                if (!IsInPlay(leader)) continue;
                if (leader.ColorMatchId != colorMatchId) continue;
                if (targetHolder != null && targetHolder.Movers.Contains(leader)) continue;

                count++;
            }

            return count;
        }

        // Mover.Dispose() clears its modifiers, so a ball wiped by Remove Color leaves a stale group behind:
        // no LongMoverModifier left => the pair is gone from the board and must not reserve slots any more.
        private static bool IsInPlay(Mover mover)
        {
            if (mover == null) return false;

            var modifiers = mover.Modifiers;
            for (int i = 0; i < modifiers.Count; i++)
            {
                if (modifiers[i] is LongMoverModifier) return true;
            }

            return false;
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

            // StopMoving must land in the SAME synchronous dispatch, otherwise MovingSpline keeps overriding
            // the transform while the holder tweens it into the slot. It runs after ReceiveMover so the
            // receive tween is built while TargetObject is still set and the seam check can still read it.
            var followerView = _registry?.GetMoverView(follower);

            holder.ReceiveMover(follower, backSlot);

            if (followerView != null) followerView.movement.StopMoving();
        }

        public void Dispose()
        {
            _arrivedSub?.Dispose();
            _arrivedSub = null;
            _groups.Clear();
        }
    }
}
