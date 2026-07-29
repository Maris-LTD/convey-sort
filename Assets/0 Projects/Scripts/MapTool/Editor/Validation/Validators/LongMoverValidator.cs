using System.Collections.Generic;
using BallSort.MapTool.Modifiers;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>A Long pair must be exactly one Leader + one Follower of the same color, in the same holder,
    /// with the follower directly below the leader in the same column (followerIndex = leaderIndex + width).</summary>
    public class LongMoverValidator : IMapValidator
    {
        public string Name => "Long Mover";

        private class Member
        {
            public HolderEntry holder;
            public int holderIndex;
            public int listIndex;
            public int width;
            public LongPairRole role;
            public int colorId;
        }

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            var groups = new Dictionary<int, List<Member>>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.movers == null) continue;

                int holderIndex = context.IndexOf(entry.view);
                int width = entry.modifier != null
                    ? entry.modifier.HolderSize.x
                    : HolderModifierConfig.DefaultHolderSize.x;

                for (int i = 0; i < entry.movers.Count; i++)
                {
                    var m = entry.movers[i];
                    var lm = m?.FirstModifier<LongMoverConfig>();
                    if (lm == null) continue;

                    if (!groups.TryGetValue(lm.groupId, out var list))
                    {
                        list = new List<Member>();
                        groups[lm.groupId] = list;
                    }

                    list.Add(new Member
                    {
                        holder = entry,
                        holderIndex = holderIndex,
                        listIndex = i,
                        width = width,
                        role = lm.role,
                        colorId = m.colorId,
                    });
                }
            }

            foreach (var kv in groups)
            {
                int groupId = kv.Key;
                var members = kv.Value;

                if (members.Count != 2)
                {
                    yield return ValidationIssue.Error(
                        $"Long group {groupId}: needs exactly 2 balls (found {members.Count}).");
                    continue;
                }

                var leader = members.Find(x => x.role == LongPairRole.Leader);
                var follower = members.Find(x => x.role == LongPairRole.Follower);

                if (leader == null || follower == null)
                {
                    yield return ValidationIssue.Error(
                        $"Long group {groupId}: needs exactly one Leader and one Follower.");
                    continue;
                }

                if (leader.holder != follower.holder)
                {
                    yield return ValidationIssue.Error(
                        $"Long group {groupId}: both balls must be in the same holder " +
                        $"(leader in {leader.holderIndex}, follower in {follower.holderIndex}).");
                    continue;
                }

                if (leader.colorId != follower.colorId)
                {
                    yield return ValidationIssue.Error(
                        $"Long group {groupId} (holder {leader.holderIndex}): the two balls must be the same color.");
                }

                if (follower.listIndex != leader.listIndex + leader.width)
                {
                    yield return ValidationIssue.Error(
                        $"Long group {groupId} (holder {leader.holderIndex}): follower must sit directly below the " +
                        $"leader in the same column (leader #{leader.listIndex}, follower #{follower.listIndex}, " +
                        $"width {leader.width}).");
                }
            }
        }
    }
}
