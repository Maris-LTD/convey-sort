using System;
using UnityEngine;

namespace Games.Modules.DailyBonus
{
    [Serializable]
    public class DailyBonusThresholds
    {
        public int playSessionMinutes;
        public int winSession;

        public int playDayMinutes;

        public int winDay;

        public int loseStreakSameLevel;

        public int loseSession;

        public int loseDay;

        public static DailyBonusThresholds DefaultD0() => new()
        {
            playSessionMinutes = 10,
            winSession = 15,
            playDayMinutes = 25,
            winDay = 25,
            loseStreakSameLevel = 3,
            loseSession = 5,
            loseDay = 8
        };

        public static DailyBonusThresholds DefaultD1Plus() => new()
        {
            playSessionMinutes = 20,
            winSession = 15,
            playDayMinutes = 45,
            winDay = 25,
            loseStreakSameLevel = 3,
            loseSession = 6,
            loseDay = 10
        };
    }
}