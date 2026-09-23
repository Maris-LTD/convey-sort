using BallSort.OutGame;
using Games.Core.Services;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public readonly struct DailyBonusEligibilityResult
    {
        public readonly bool Eligible;
        public readonly bool IsException;

        public DailyBonusEligibilityResult(bool eligible, bool isException)
        {
            Eligible = eligible;
            IsException = isException;
        }
    }

    public class DailyBonusEligibility
    {
        private readonly IPlayerActivityLog _activity;

        public DailyBonusEligibility(IPlayerActivityLog activity)
        {
            _activity = activity;
        }

        public DailyBonusEligibilityResult Check(DailyBonusConfig config)
        {
            PlayerActivitySnapshot activity = _activity.Capture();

            bool isD0 = activity.DaysSinceInstall == 0;
            DailyBonusThresholds t = config.GetThresholds(isD0);

            double playSessionMin = activity.SessionPlaySeconds / 60d;
            double playDayMin = activity.DayPlaySeconds / 60d;

            bool winGroup = playSessionMin >= t.playSessionMinutes || activity.WinsThisSession >= t.winSession ||
                            playDayMin >= t.playDayMinutes || activity.WinsToday >= t.winDay;

            // loseStreakDay chứ KHÔNG phải lastTryAgainNum: cái sau là counter lifetime, chỉ reset
            // khi user thắng -> tắt app lúc đang thua streak >= 4 là mọi ngày sau popup bắn ngay.
            bool loseGroup = activity.LoseStreakToday > t.loseStreakSameLevel || activity.LossesThisSession > t.loseSession ||
                             activity.LossesToday > t.loseDay;

            return new DailyBonusEligibilityResult(winGroup || loseGroup, loseGroup);
        }
    }
}
