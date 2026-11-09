using System;
using System.Collections.Generic;
using Games.Core.Events;
using Games.Core.Services;

namespace Games.Modules.DailyTasks
{
    public class DailyTasksController : IDailyTasksController, IDisposable
    {
        private readonly DailyTasksConfig _config;
        private readonly IModuleSaveStore _store;
        private readonly Func<DateTime> _nowUtc;
        private readonly DailyTasksRewardClaimer _claimer;
        private readonly DailyTasksTracker _tracker;
        private DailyTasksSaveData _save;

        public DailyTasksController(
            DailyTasksConfig config,
            IModuleSaveStore store,
            Func<DateTime> nowUtc,
            IRewardGranter granter = null,
            IEventBus eventBus = null)
        {
            _config = config;
            _store = store;
            _nowUtc = nowUtc;
            _claimer = new DailyTasksRewardClaimer(config, store, granter);
            _save = Load();
            EnsureCurrentDay();
            if (eventBus != null)
                _tracker = new DailyTasksTracker(this, eventBus);
        }

        public void Dispose() => _tracker?.Dispose();
        public int GetStartAtLevel() => _config != null ? _config.StartAtLevel : 1;
        public bool IsFeatureUnlocked(int currentLevel) => currentLevel >= GetStartAtLevel();

        public int GetCurrentActivityPoints()
        {
            EnsureCurrentDay();
            return _save.currentActivityPoints;
        }

        public IReadOnlyList<DailyTaskConfigEntry> GetTasks() =>
            _config != null && _config.Tasks != null ? _config.Tasks : Array.Empty<DailyTaskConfigEntry>();

        public DailyTaskConfigEntry GetTask(string taskId)
        {
            if (string.IsNullOrEmpty(taskId))
                return null;
            IReadOnlyList<DailyTaskConfigEntry> tasks = GetTasks();
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i] != null && tasks[i].taskId == taskId)
                    return tasks[i];
            }
            return null;
        }

        public DailyTaskState GetTaskState(string taskId, int playerLevel = int.MaxValue)
        {
            EnsureCurrentDay();
            if (!IsFeatureUnlocked(playerLevel))
                return DailyTaskState.Locked;
            DailyTaskConfigEntry task = GetTask(taskId);
            if (task == null)
                return DailyTaskState.Locked;
            TaskProgressSaveData progress = FindTaskProgress(taskId);
            if (progress != null && progress.isClaimed)
                return DailyTaskState.Claimed;
            int current = progress != null ? progress.currentProgress : 0;
            return current >= task.targetProgress ? DailyTaskState.Claimable : DailyTaskState.InProgress;
        }

        public int GetTaskProgress(string taskId)
        {
            EnsureCurrentDay();
            TaskProgressSaveData progress = FindTaskProgress(taskId);
            return progress != null ? progress.currentProgress : 0;
        }

        public IReadOnlyList<DailyChestMilestone> GetChestMilestones() =>
            _config != null && _config.ChestMilestones != null ? _config.ChestMilestones : Array.Empty<DailyChestMilestone>();

        public DailyChestMilestone GetChestMilestone(string milestoneId)
        {
            if (string.IsNullOrEmpty(milestoneId))
                return null;
            IReadOnlyList<DailyChestMilestone> milestones = GetChestMilestones();
            for (int i = 0; i < milestones.Count; i++)
            {
                if (milestones[i] != null && milestones[i].milestoneId == milestoneId)
                    return milestones[i];
            }
            return null;
        }

        public DailyChestState GetChestState(string milestoneId)
        {
            EnsureCurrentDay();
            if (_save.claimedMilestoneIds != null && _save.claimedMilestoneIds.Contains(milestoneId))
                return DailyChestState.Claimed;
            DailyChestMilestone milestone = GetChestMilestone(milestoneId);
            if (milestone == null)
                return DailyChestState.Locked;
            return _save.currentActivityPoints >= milestone.requiredPoints ? DailyChestState.Claimable : DailyChestState.Locked;
        }

        public bool AddProgress(DailyTaskType taskType, int amount = 1)
        {
            if (amount <= 0)
                return false;
            EnsureCurrentDay();
            IReadOnlyList<DailyTaskConfigEntry> tasks = GetTasks();
            bool changed = false;
            for (int i = 0; i < tasks.Count; i++)
            {
                DailyTaskConfigEntry task = tasks[i];
                if (task == null || task.taskType != taskType)
                    continue;
                TaskProgressSaveData progress = FindTaskProgress(task.taskId);
                if (progress == null)
                {
                    progress = new TaskProgressSaveData { taskId = task.taskId, currentProgress = 0 };
                    _save.tasks ??= new List<TaskProgressSaveData>();
                    _save.tasks.Add(progress);
                }
                if (progress.isClaimed)
                    continue;
                if (progress.currentProgress < task.targetProgress)
                {
                    progress.currentProgress = Math.Min(progress.currentProgress + amount, task.targetProgress);
                    changed = true;
                }
            }
            if (changed)
                _store?.Save(DailyTasksIds.ModuleId, _save);
            return changed;
        }

        public bool TrackProgress(DailyTaskType taskType, int amount = 1) => AddProgress(taskType, amount);

        public bool TryClaimTask(int taskIndex)
        {
            IReadOnlyList<DailyTaskConfigEntry> tasks = GetTasks();
            return taskIndex >= 0 && taskIndex < tasks.Count && tasks[taskIndex] != null && TryClaimTask(tasks[taskIndex].taskId);
        }

        public bool TryClaimTask(string taskId)
        {
            EnsureCurrentDay();
            return _claimer != null && _claimer.TryClaimTask(_save, taskId);
        }

        public bool TryClaimChest(int chestIndex)
        {
            IReadOnlyList<DailyChestMilestone> milestones = GetChestMilestones();
            return chestIndex >= 0 && chestIndex < milestones.Count && milestones[chestIndex] != null && TryClaimChest(milestones[chestIndex].milestoneId);
        }

        public bool TryClaimChest(string milestoneId)
        {
            EnsureCurrentDay();
            return _claimer != null && _claimer.TryClaimChest(_save, milestoneId);
        }

        public bool HasAnyClaimable()
        {
            EnsureCurrentDay();
            IReadOnlyList<DailyTaskConfigEntry> tasks = GetTasks();
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i] != null && GetTaskState(tasks[i].taskId) == DailyTaskState.Claimable)
                    return true;
            }
            IReadOnlyList<DailyChestMilestone> milestones = GetChestMilestones();
            for (int i = 0; i < milestones.Count; i++)
            {
                if (milestones[i] != null && GetChestState(milestones[i].milestoneId) == DailyChestState.Claimable)
                    return true;
            }
            return false;
        }

        public void EnsureCurrentDay()
        {
            _save = Load();
            DateTime nowUtc = _nowUtc();
            if (_save.lastResetUtcTicks <= 0)
            {
                ResetSaveDay(nowUtc.Ticks);
                return;
            }
            if (nowUtc.Ticks < _save.lastResetUtcTicks)
                return;
            DateTime lastLocal = new DateTime(_save.lastResetUtcTicks, DateTimeKind.Utc).ToLocalTime();
            DateTime nowLocal = DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc).ToLocalTime();
            if (nowLocal.Date > lastLocal.Date)
                ResetSaveDay(nowUtc.Ticks);
        }

        public void ForceResetDay()
        {
            _save = Load();
            ResetSaveDay(_nowUtc().Ticks);
        }

        public long GetLastResetUtcTicks()
        {
            EnsureCurrentDay();
            return _save.lastResetUtcTicks;
        }

        private void ResetSaveDay(long ticks)
        {
            _save.lastResetUtcTicks = ticks;
            _save.currentActivityPoints = 0;
            _save.tasks = new List<TaskProgressSaveData>();
            _save.claimedMilestoneIds = new List<string>();
            _store?.Save(DailyTasksIds.ModuleId, _save);
        }

        private TaskProgressSaveData FindTaskProgress(string taskId)
        {
            if (_save.tasks == null || string.IsNullOrEmpty(taskId))
                return null;
            for (int i = 0; i < _save.tasks.Count; i++)
            {
                if (_save.tasks[i] != null && _save.tasks[i].taskId == taskId)
                    return _save.tasks[i];
            }
            return null;
        }

        private DailyTasksSaveData Load() =>
            _store != null
                ? _store.Load<DailyTasksSaveData>(DailyTasksIds.ModuleId) ?? new DailyTasksSaveData()
                : _save ?? new DailyTasksSaveData();
    }
}
