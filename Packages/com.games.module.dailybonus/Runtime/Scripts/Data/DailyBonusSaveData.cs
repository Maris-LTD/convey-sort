using System;

namespace Games.Modules.DailyBonus
{
    [Serializable]
    public class DailyBonusSaveData
    {
        public int lastClaimDayIndex = -1; // -1 : chua claim
        public long lastClaimUtcTicks;
        public int totalClaimed;          // so ngay da nhan, cap boi DailyBonusConfig.MaxClaimDays

        /// <summary>
        /// Mốc "1 ngày" tính theo NGÀY LỊCH LOCAL của máy user, dựa trên timestamp claim
        /// tuyệt đối (<see cref="lastClaimUtcTicks"/>), KHÔNG dựa vào rrDay nữa.
        /// Lý do: rrDay = (nowUtc.Date - installDay).Days nên nó sang ngày mới lúc 00:00 UTC
        /// = 07:00 (GMT+7) / 19:00 (GMT-5) local. User claim ngay trước mốc đó rồi chơi tiếp
        /// vài phút là index đổi -> nhận lần 2 trong cùng 1 ngày. Ngoài ra rrDay còn phụ thuộc
        /// installDayTicks (fallback = hôm nay khi = 0) nên không đủ tin cậy làm khoá.
        /// </summary>
        public bool HasClaimedToday(int todayDayIndex, DateTime nowUtc)
        {
            // Save cũ / chưa từng claim: không có timestamp -> dùng lại logic dayIndex.
            if (lastClaimUtcTicks <= 0)
                return lastClaimDayIndex == todayDayIndex;

            DateTime lastLocal = new DateTime(lastClaimUtcTicks, DateTimeKind.Utc).ToLocalTime();
            DateTime nowLocal = DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc).ToLocalTime();

            // Đồng hồ máy bị kéo lùi về trước lần claim -> coi như đã nhận, không mở lại.
            if (nowLocal < lastLocal)
                return true;

            return nowLocal.Date == lastLocal.Date;
        }

        public bool HasClaimedAllDays(int maxClaimDays) => totalClaimed >= maxClaimDays;

        /// <summary>
        /// Save từ bản chưa có <see cref="totalClaimed"/> deserialize ra 0 dù user đã nhận vài
        /// ngày -> được nhận lại đủ 15 ngày.
        /// </summary>
        public void Migrate()
        {
            if (totalClaimed < 0)
                totalClaimed = 0;

            if (totalClaimed == 0 && (lastClaimUtcTicks > 0 || lastClaimDayIndex >= 0))
                totalClaimed = 1;
        }

        public void MarkClaimed(int todayDayIndex, long nowUtcTicks)
        {
            lastClaimDayIndex = todayDayIndex;
            lastClaimUtcTicks = nowUtcTicks;
            totalClaimed++;
        }
    }
}