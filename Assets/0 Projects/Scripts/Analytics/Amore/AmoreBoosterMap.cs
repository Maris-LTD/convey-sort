using System;
using System.Linq;
using BallSort.Gameplay;
using Electron.Eject;
using AmoreData = global::GameData;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Thứ tự booster dùng cho Amore: bc_1..bc_4 / bu_1..bu_4 / but_1..but_4 xếp theo ĐÚNG THỨ TỰ UNLOCK
    /// (booster unlock sớm nhất = index 0 = *_1). Booster CHƯA UNLOCK luôn gửi 0.
    ///
    /// Độc lập hoàn toàn với phần log LiveOps — chỉ đọc dữ liệu, không sửa gì.
    /// </summary>
    public static class AmoreBoosterMap
    {
        private static readonly BoosterType[] Fallback =
        {
            BoosterType.Undo, BoosterType.Shuffle, BoosterType.AddSlot, BoosterType.RemoveColor
        };

        // Cache thứ tự để index không nhảy giữa các event trong cùng session.
        private static BoosterType[] _order;

        public static BoosterType[] Order
        {
            get
            {
                if (_order != null) return _order;

                var inv = Eject.GetService<IBoosterInventory>();
                if (inv == null) return Fallback; // chưa vào gameplay -> chưa cache, dùng tạm

                _order = Fallback.OrderBy(t => inv.GetUnlockLevel(t)).ThenBy(t => (int)t).ToArray();
                return _order;
            }
        }

        /// <summary>Index 0..3 của booster theo thứ tự unlock; -1 nếu không xác định.</summary>
        public static int IndexOf(BoosterType type) => Array.IndexOf(Order, type);

        /// <summary>bc_1..bc_4: số booster đang có lúc gửi event; CHƯA UNLOCK = 0.</summary>
        public static int[] Counts()
        {
            var result = new int[4];
            var inv = Eject.GetService<IBoosterInventory>();
            if (inv == null) return result;

            var order = Order;
            for (var i = 0; i < order.Length && i < result.Length; i++)
            {
                result[i] = inv.IsUnlocked(order[i]) ? Math.Max(0, inv.GetQuantity(order[i])) : 0;
            }
            return result;
        }

        // bu_1..bu_4 / but_1..but_4 — counter đã được AmoreAnalyticsAdapter ghi theo index unlock.
        public static int[] UsedInLevel() => new[]
        {
            AmoreData.booster_1_UsedInLevel,
            AmoreData.booster_2_UsedInLevel,
            AmoreData.booster_3_UsedInLevel,
            AmoreData.booster_4_UsedInLevel,
        };

        public static int[] UsedUntilEndLevel() => new[]
        {
            AmoreData.booster_1_UsedUntilEndLevel,
            AmoreData.booster_2_UsedUntilEndLevel,
            AmoreData.booster_3_UsedUntilEndLevel,
            AmoreData.booster_4_UsedUntilEndLevel,
        };
    }
}
