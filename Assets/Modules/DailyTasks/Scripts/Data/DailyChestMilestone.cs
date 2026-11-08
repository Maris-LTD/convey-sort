using System;
using UnityEngine;

namespace Games.Modules.DailyTasks
{
    [Serializable]
    public class DailyChestMilestone
    {
        public string milestoneId;
        [Min(1)] public int requiredPoints = 20;
        public DailyTaskReward reward;
    }
}
