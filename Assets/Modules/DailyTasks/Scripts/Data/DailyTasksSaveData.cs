using System;
using System.Collections.Generic;

namespace Games.Modules.DailyTasks
{
    [Serializable]
    public class TaskProgressSaveData
    {
        public string taskId;
        public int currentProgress;
        public bool isClaimed;
    }

    [Serializable]
    public class DailyTasksSaveData
    {
        public long lastResetUtcTicks;
        public int currentActivityPoints;
        public List<TaskProgressSaveData> tasks = new();
        public List<string> claimedMilestoneIds = new();
    }
}
