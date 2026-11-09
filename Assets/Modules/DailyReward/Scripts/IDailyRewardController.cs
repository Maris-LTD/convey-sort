namespace Games.Modules.DailyReward
{
    public interface IDailyRewardController
    {
        int GetCycleDays();
        int GetStartAtLevel();
        int GetCurrentDayIndex();
        DailyRewardDayState GetDayState(int dayIndex);
        DailyRewardEntry GetReward(int dayIndex);
        bool CanClaimToday();
        bool HasAutoShownToday();
        void MarkAutoShownToday();
        bool TryClaim();
        bool TryClaimDouble();
        bool TryClaim(int multiplier);
    }
}
