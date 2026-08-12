using System;
using System.Collections.Generic;

namespace BallSort.UserSegment
{
    [Serializable]
    public class SegmentTrackingData
    {
        #region Engagement

        public int sessionTotal;
        public int dayTotal;
        public long installDayTicks;   // UTC Ticks, 0 = chưa set
        public long lastPauseTicks;    // UTC Ticks lần pause gần nhất (gộp session < 5p)
        public long sessionStartTicks; // UTC Ticks mốc tính play time của session hiện tại
        public List<int> loginDays;    // RR-day theo ngày install: {0,1,30,...}
        public List<int> sessionsByDays;
        public List<long> playTimes;   // giây, song song loginDays
        public int matchPlayNum;

        #endregion

        #region Skill & Behaviour

        public int failNum;
        public int tryAgainNum;
        public int lastTryAgainNum;
        public int firstTryWinNum;

        public int winSession;
        public int loseSession;
        public int winDay;
        public int loseDay;

        public int loseStreakDay; // streak thua trong NGÀY LOCAL (lastTryAgainNum là counter lifetime)

        // Mốc "ngày" cho Daily Bonus: tính theo NGÀY LỊCH LOCAL để đồng bộ với cổng claim
        // (DailyBonusSaveData.HasClaimedToday cũng dùng local date). Tách khỏi rrDay/UTC vì
        // rrDay chỉ dùng cho analytics & phân loại D0/D1 (install-based).
        public long dailyDayLocalTicks; // ticks của local .Date lần reset day-counter gần nhất, 0 = chưa set
        public long dayPlaySeconds;     // giây chơi tích luỹ trong NGÀY LOCAL hiện tại (song song winDay/loseDay)
        public long sessionPlaySeconds; // giây chơi đã flush của SESSION hiện tại (session gộp qua pause < 5p)

        #endregion

        #region Monetization

        public int intertitialOpen;
        public int intertitialClose;
        public int rewardVideoOpen;
        public int rewardVideoClose;
        public int rewardVideoMax;
        public int rewardInLevelCount; // working state: rw booster in-game đã xem trong level hiện tại

        #endregion

        #region  Movitation

        public int eventDisplay;
        public int eventJoinNum;
        public int eventClaimGiftNum;
        public int clanVisitNum;
        public int clanRequest;
        public int clanHelp;
        public int leaderBoardVisitNum;
        public int rivalEventDisplayNum;
        public int rivalEventJoinNum;

        #endregion

        #region Booster Usage Pattern

        public int reviveBoosterUse;
        public int rwReviveBoosterUse;
        public int boosterUse;
        public int rwBoosterUse;
        public int boosterUseInFirst;
        public int boosterUseAfterFail;
        public int boosterInventoryValue;

        #endregion

        public SegmentTrackingData()
        {
            loginDays = new List<int>();
            sessionsByDays = new List<int>();
            playTimes = new List<long>();
        }
    }
}