using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.DailyTasks
{
    public class DailyTasksRewardClaimer
    {
        private readonly DailyTasksConfig _config;
        private readonly IModuleSaveStore _store;
        private readonly IRewardGranter _granter;

        public DailyTasksRewardClaimer(
            DailyTasksConfig config,
            IModuleSaveStore store,
            IRewardGranter granter)
        {
            _config = config;
            _store = store;
            _granter = granter;
        }

        public bool TryClaimTask(DailyTasksSaveData save, string taskId)
        {
            if (save == null || string.IsNullOrEmpty(taskId))
                return false;

            DailyTaskConfigEntry task = FindTaskConfig(taskId);
            if (task == null)
                return false;

            TaskProgressSaveData progress = FindProgress(save, taskId);
            int current = progress != null ? progress.currentProgress : 0;
            if ((progress != null && progress.isClaimed) || current < task.targetProgress)
                return false;

            if (progress == null)
            {
                progress = new TaskProgressSaveData { taskId = taskId, currentProgress = current };
                save.tasks ??= new List<TaskProgressSaveData>();
                save.tasks.Add(progress);
            }

            progress.isClaimed = true;
            save.currentActivityPoints += task.activityPoints;
            _store?.Save(DailyTasksIds.ModuleId, save);

            GrantReward(task.reward);
            return true;
        }

        public bool TryClaimChest(DailyTasksSaveData save, string milestoneId)
        {
            if (save == null || string.IsNullOrEmpty(milestoneId))
                return false;

            DailyChestMilestone milestone = FindMilestoneConfig(milestoneId);
            if (milestone == null)
                return false;

            save.claimedMilestoneIds ??= new List<string>();
            if (save.claimedMilestoneIds.Contains(milestoneId) || save.currentActivityPoints < milestone.requiredPoints)
                return false;

            save.claimedMilestoneIds.Add(milestoneId);
            _store?.Save(DailyTasksIds.ModuleId, save);

            GrantReward(milestone.reward);
            return true;
        }

        private DailyTaskConfigEntry FindTaskConfig(string taskId)
        {
            if (_config == null || _config.Tasks == null)
                return null;

            for (int i = 0; i < _config.Tasks.Count; i++)
            {
                if (_config.Tasks[i] != null && _config.Tasks[i].taskId == taskId)
                    return _config.Tasks[i];
            }

            return null;
        }

        private DailyChestMilestone FindMilestoneConfig(string milestoneId)
        {
            if (_config == null || _config.ChestMilestones == null)
                return null;

            for (int i = 0; i < _config.ChestMilestones.Count; i++)
            {
                if (_config.ChestMilestones[i] != null && _config.ChestMilestones[i].milestoneId == milestoneId)
                    return _config.ChestMilestones[i];
            }

            return null;
        }

        private static TaskProgressSaveData FindProgress(DailyTasksSaveData save, string taskId)
        {
            if (save.tasks == null)
                return null;

            for (int i = 0; i < save.tasks.Count; i++)
            {
                if (save.tasks[i] != null && save.tasks[i].taskId == taskId)
                    return save.tasks[i];
            }

            return null;
        }

        private void GrantReward(DailyTaskReward reward)
        {
            if (reward == null || reward.amount <= 0 || !Enum.IsDefined(typeof(ItemType), reward.itemType))
                return;

            var rewardData = new RewardData(reward.itemType, reward.amount);
            try
            {
                _granter?.GrantAll(new[] { rewardData }, DailyTasksIds.Source);
            }
            catch (Exception)
            {
            }
        }
    }
}
