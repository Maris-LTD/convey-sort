using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;

namespace BallSort.LevelBalance
{
    public static class HolderMechanicInspector
    {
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

        public static void CollectSameColorIds(IEnumerable<HolderData> holders, HashSet<int> result)
        {
            if (holders == null || result == null) return;

            foreach (var holder in holders)
            {
                if (holder == null) continue;

                var mechanics = SafeParse(holder.metaData);
                if (mechanics == null) continue;

                for (int i = 0; i < mechanics.Count; i++)
                {
                    var entry = mechanics[i];
                    if (entry == null || entry.mechanicType != (int)MechanicType.SameColor) continue;
                    if (int.TryParse(entry.mechanicData, out int colorId)) result.Add(colorId);
                }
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
