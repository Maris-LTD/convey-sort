using System;

namespace Games.Modules.MagicStreak
{
    [Serializable]
    public class MagicStreakSaveData
    {
        public int count = 1;
        public int progress;
        public int claimedMilestones;
        public long eventStartTimeTicks;
        public bool eventCompleted;
        public int activationWeek;
        public bool introScrolled;
        public int shownStreak;
    }
}
