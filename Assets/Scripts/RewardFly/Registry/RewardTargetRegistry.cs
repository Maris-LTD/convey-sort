using System.Collections.Generic;

namespace MNV.RewardFly
{
    public class RewardTargetRegistry : IRewardTargetRegistry
    {
        private readonly Dictionary<RewardTargetId, RewardTargetAnchor> _anchors = new();

        public void Register(RewardTargetId id, RewardTargetAnchor anchor)
        {
            if (id == RewardTargetId.None || anchor == null)
                return;

            _anchors[id] = anchor;
        }

        public void Unregister(RewardTargetId id, RewardTargetAnchor anchor)
        {
            if (_anchors.TryGetValue(id, out var current) && current == anchor)
                _anchors.Remove(id);
        }

        public bool TryGet(RewardTargetId id, out RewardTargetAnchor anchor)
        {
            return _anchors.TryGetValue(id, out anchor) && anchor != null;
        }
    }
}
