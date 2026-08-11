using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using UnityEngine;

namespace BallSort.LevelBalance
{
    public static class HolderMechanicInspector
    {
        private const int LongMoverLeaderRole = 0;

        private static readonly MechanicType[] ColorBoundHolderMechanics =
        {
            MechanicType.SameColor, MechanicType.Container, MechanicType.Locked
        };

        private static readonly MechanicType[] ColorBoundMoverMechanics = { MechanicType.Locked };

        private static readonly MechanicType[] StarMechanics = { MechanicType.Star };

        public static bool IsStarHolder(HolderData holder) => HasAnyHolderMechanic(holder, StarMechanics);

        public static bool IsStarMover(MoverData mover) => HasAnyMoverMechanic(mover, StarMechanics);


        public static bool IsNormalHolder(HolderData holder)
        {
            if (holder == null) return false;

            var mechanics = SafeParse(holder.metaData);
            if (mechanics == null) return true;

            for (int i = 0; i < mechanics.Count; i++)
            {
                if (mechanics[i] != null && mechanics[i].mechanicType != (int)MechanicType.None) return false;
            }
            return true;
        }

        // Mover mang mechanic (Hidden/Frozen/Lock/LongMover...) phụ thuộc vị trí trong khay,
        // tráo layer sẽ phá cặp/trạng thái nên loại luôn khay chứa chúng.
        public static bool HasModifiedMover(HolderData holder)
        {
            if (holder?.movers == null) return false;

            for (int i = 0; i < holder.movers.Count; i++)
            {
                var mover = holder.movers[i];
                if (mover != null && !string.IsNullOrWhiteSpace(mover.metaData)) return true;
            }
            return false;
        }

        public static bool HasAnyHolderMechanic(HolderData holder, params MechanicType[] types)
        {
            return holder != null && ContainsAny(SafeParse(holder.metaData), types);
        }

        public static bool HasAnyMoverMechanic(MoverData mover, params MechanicType[] types)
        {
            return mover != null && ContainsAny(SafeParse(mover.metaData), types);
        }

        public static bool IsLongMoverLeader(MoverData mover)
        {
            if (mover == null) return false;

            var mechanics = SafeParse(mover.metaData);
            if (mechanics == null) return false;

            for (int i = 0; i < mechanics.Count; i++)
            {
                var entry = mechanics[i];
                if (entry == null || entry.mechanicType != (int)MechanicType.LongMover) continue;

                try
                {
                    var meta = JsonUtility.FromJson<LongMoverMetaData>(entry.mechanicData);
                    if (meta != null && meta.role == LongMoverLeaderRole) return true;
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        private static bool ContainsAny(List<MechanicEntry> mechanics, MechanicType[] types)
        {
            if (mechanics == null || types == null) return false;

            for (int i = 0; i < mechanics.Count; i++)
            {
                var entry = mechanics[i];
                if (entry != null && IsOneOf(entry.mechanicType, types)) return true;
            }
            return false;
        }

        private static bool IsOneOf(int mechanicType, MechanicType[] types)
        {
            for (int i = 0; i < types.Length; i++)
            {
                if (mechanicType == (int)types[i]) return true;
            }
            return false;
        }

        // Các mechanic dưới đây nhúng colorId vào metaData, và metaData KHÔNG được remap khi đổi màu. Nếu đổi
        // một màu đang bị chúng tham chiếu thì container/lock sẽ chờ một màu không còn tồn tại => level stuck.
        public static void CollectMechanicColorIds(IEnumerable<HolderData> holders, HashSet<int> result)
        {
            if (holders == null || result == null) return;

            foreach (var holder in holders)
            {
                if (holder == null) continue;

                CollectColorIds(SafeParse(holder.metaData), ColorBoundHolderMechanics, result);

                if (holder.movers == null) continue;
                for (int i = 0; i < holder.movers.Count; i++)
                {
                    var mover = holder.movers[i];
                    var mechanics = SafeParse(mover?.metaData);
                    CollectColorIds(mechanics, ColorBoundMoverMechanics, result);
                    CollectCamouflageColorIds(mover, mechanics, result);
                }
            }
        }

        // Camo ball mang chính màu ngụy trang trong colorId, và màu đó là KHOÁ tra cứu vào
        // LevelData.camouflageData. Đổi nó đi thì hàng đợi lộ diện không tìm thấy nhóm nào => level kẹt.
        private static void CollectCamouflageColorIds(MoverData mover, List<MechanicEntry> mechanics,
            HashSet<int> result)
        {
            if (mover == null || mechanics == null || mover.colorId < 0) return;

            for (int i = 0; i < mechanics.Count; i++)
            {
                var entry = mechanics[i];
                if (entry == null || entry.mechanicType != (int)MechanicType.Camouflage) continue;

                result.Add(mover.colorId);
                return;
            }
        }

        /// <summary>
        /// Màu do bảng lộ diện tham chiếu (cả màu camo lẫn màu thật sau khi lột). Chúng nằm ngoài
        /// <c>HolderData</c> nên pass đổi màu phải nạp riêng, nếu không camo sẽ lộ ra màu không còn tồn tại.
        /// </summary>
        public static void CollectCamouflageDataColorIds(IEnumerable<CamouflageData> camouflageData,
            HashSet<int> result)
        {
            if (camouflageData == null || result == null) return;

            foreach (var group in camouflageData)
            {
                if (group == null) continue;
                if (group.colorId >= 0) result.Add(group.colorId);

                if (group.ballRevealData == null) continue;
                foreach (var reveal in group.ballRevealData)
                {
                    if (reveal != null && reveal.colorId >= 0) result.Add(reveal.colorId);
                }
            }
        }

        private static void CollectColorIds(List<MechanicEntry> mechanics, MechanicType[] types,
            HashSet<int> result)
        {
            if (mechanics == null) return;

            for (int i = 0; i < mechanics.Count; i++)
            {
                var entry = mechanics[i];
                if (entry == null || !IsOneOf(entry.mechanicType, types)) continue;
                if (int.TryParse(entry.mechanicData, out int colorId) && colorId >= 0) result.Add(colorId);
            }
        }

        private static List<MechanicEntry> SafeParse(string metaData)
        {
            try
            {
                return ModifierFactory.ParseMechanics(metaData);
            }
            catch
            {
                return null;
            }
        }
    }
}
