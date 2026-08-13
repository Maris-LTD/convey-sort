using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class ExclusiveKeys
    {
        public static string Of(Mover mover)
        {
            if (mover == null) return null;

            foreach (var mod in mover.Modifiers)
            {
                if (mod is not IExclusiveMoverModifier exclusive) continue;

                if (mover.IsMaskedBehindOuterLayer(mod)) continue;

                return exclusive.ExclusiveKey;
            }
            return null;
        }

        public static string Of(IReadOnlyList<IHolderModifier> modifiers)
        {
            if (modifiers == null) return null;

            foreach (var mod in modifiers)
            {
                if (mod is IExclusiveHolderModifier exclusive) return exclusive.ExclusiveKey;
            }
            return null;
        }

        /// <summary>True nếu có ball nào trong holder không thuộc về holder này theo khoá độc quyền.</summary>
        public static bool HasMismatch(IReadOnlyList<Mover> movers, IReadOnlyList<IHolderModifier> modifiers)
        {
            if (movers == null) return false;

            string holderKey = Of(modifiers);
            for (int i = 0; i < movers.Count; i++)
            {
                if (movers[i] == null) continue;
                if (Of(movers[i]) != holderKey) return true;
            }
            return false;
        }
    }
}
