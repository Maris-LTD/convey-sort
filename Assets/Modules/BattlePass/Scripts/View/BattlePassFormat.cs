using System;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public static class BattlePassFormat
    {
        public const string CompletedText = "Completed";

        public static string Remaining(TimeSpan time)
        {
            if (time < TimeSpan.Zero)
                time = TimeSpan.Zero;

            if (time.Days > 0)
                return $"{time.Days}d{time.Hours:00}h";

            if (time.Hours > 0)
                return $"{time.Hours}h{time.Minutes:00}m";

            return $"{time.Minutes}m{time.Seconds:00}s";
        }

        public static string Amount(RewardData reward)
        {
            if (reward.itemType != ItemType.Live)
                return $"x{reward.amount}";

            return reward.amount < 60 ? reward.amount + "m" : reward.amount / 60 + "h";
        }
    }
}
