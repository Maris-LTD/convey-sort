using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class ChainedRelease
    {

        public static ChainedMoverModifier GetModifier(Mover mover)
        {
            if (mover == null) return null;

            var modifiers = mover.Modifiers;
            for (int i = 0; i < modifiers.Count; i++)
            {
                if (modifiers[i] is ChainedMoverModifier chained) return chained;
            }
            return null;
        }
        
        public static bool TryGetLiveBlock(Mover mover, List<Mover> buffer)
        {
            var modifier = GetModifier(mover);
            var group = modifier?.Group;
            return group != null && group.TryGetLiveBlock(modifier.Order, buffer);
        }


        public static bool TryBuildReleaseSet(IReadOnlyList<Mover> holderMovers, Mover clicked,
            List<Mover> buffer, List<int> indices)
        {
            indices.Clear();
            if (!TryGetLiveBlock(clicked, buffer)) return false;

            for (int i = 0; i < holderMovers.Count; i++)
            {
                var mover = holderMovers[i];
                if (mover == null || !buffer.Contains(mover)) continue;

                if (!mover.CanClick)
                {
                    indices.Clear();
                    return false;
                }
                indices.Add(i);
            }

            if (indices.Count != buffer.Count)
            {
                indices.Clear();
                return false;
            }
            return true;
        }
    }
}
