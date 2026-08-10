using System;
using Amobear.Core;
using MNV;

namespace BallSort.Analytics.Amore
{

    public static class AmoreContext
    {

        private static int _pinnedLevel;

        public static void PinLevel(int level) => _pinnedLevel = level;

        private static int CurrentLevel =>
            _pinnedLevel > 0 && AmorePosition.IsInGame ? _pinnedLevel : UserData.Level;

        public static AnalyticContext Current
        {
            get
            {
                AmoreSession.EnsureInitialized();
                var now = DateTime.UtcNow;
                var level = CurrentLevel;
                return new AnalyticContext
                {
                    LevelId = level,        // UserDataModel.level là 1-based
                    LevelDisplay = level,
                    TimeSinceInstall = Seconds(now - AmoreSession.FirstOpenUtc),
                    TimeSinceOpenApp = Seconds(now - AmoreSession.LastOpenUtc),
                    DaysPlayed = AmoreSession.DaysPlayed,
                    IsOnline = AnalyticUtils.CheckOnline(),
                };
            }
        }

        private static double Seconds(TimeSpan span) => span.TotalSeconds > 0 ? span.TotalSeconds : 0;
    }
}
