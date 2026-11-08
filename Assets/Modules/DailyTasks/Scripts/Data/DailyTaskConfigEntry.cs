using System;
using UnityEngine;

namespace Games.Modules.DailyTasks
{
    [Serializable]
    public class DailyTaskConfigEntry
    {
        public string taskId;
        public DailyTaskType taskType;
        public string taskTitle;
        [Min(1)] public int targetProgress = 1;
        [Min(1)] public int activityPoints = 10;
        public DailyTaskReward reward;
    }
}
