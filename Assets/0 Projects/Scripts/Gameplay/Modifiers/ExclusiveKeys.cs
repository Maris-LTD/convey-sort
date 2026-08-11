using System.Collections.Generic;

namespace BallSort.Gameplay
{
    /// <summary>
    /// Ball và holder mang khoá độc quyền phải khớp nhau: star ball chỉ thuộc về Star holder và ngược lại.
    /// Dùng chung cho cả lúc nhận ball (<see cref="MoverReceptionValidator"/>) lẫn lúc xét hoàn thành
    /// (<see cref="HolderCompletion"/>) — hai chỗ này bắt buộc phải cùng một định nghĩa, nếu không sẽ có
    /// trạng thái lọt lưới: ball chuyển thành star KHI ĐÃ nằm trong holder (camo lột ra Star) thì luật
    /// reception không bắt được, và holder thường sẽ được tính là xong với star ball bên trong.
    /// </summary>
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
