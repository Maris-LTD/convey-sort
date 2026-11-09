using System.Collections.Generic;

namespace Games.Modules.DailyTasks
{
    public interface IDailyTasksController
    {
        int GetStartAtLevel();
        bool IsFeatureUnlocked(int currentLevel);
        int GetCurrentActivityPoints();
        IReadOnlyList<DailyTaskConfigEntry> GetTasks();
        DailyTaskConfigEntry GetTask(string taskId);
        DailyTaskState GetTaskState(string taskId, int playerLevel = int.MaxValue);
        int GetTaskProgress(string taskId);
        IReadOnlyList<DailyChestMilestone> GetChestMilestones();
        DailyChestMilestone GetChestMilestone(string milestoneId);
        DailyChestState GetChestState(string milestoneId);
        bool AddProgress(DailyTaskType taskType, int amount = 1);
        bool TrackProgress(DailyTaskType taskType, int amount = 1);
        bool TryClaimTask(int taskIndex);
        bool TryClaimTask(string taskId);
        bool TryClaimChest(int chestIndex);
        bool TryClaimChest(string milestoneId);
        bool HasAnyClaimable();
        void EnsureCurrentDay();
        void ForceResetDay();
        long GetLastResetUtcTicks();
    }
}
