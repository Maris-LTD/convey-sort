using System;
using System.Text;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;

namespace Games.Modules.DailyTasks
{
    public sealed class DailyTasksDebugActions
    {
        private readonly DailyTasksController _controller;
        private readonly IModuleSaveStore _store;
        private readonly IEventBus _eventBus;
        private readonly StringBuilder _builder = new();

        public DailyTasksDebugActions(
            DailyTasksController controller,
            IModuleSaveStore store,
            IEventBus eventBus)
        {
            _controller = controller;
            _store = store;
            _eventBus = eventBus;
        }

        public string BuildReport()
        {
            _builder.Clear();
            _builder.Append("<b>Điểm Năng Động:</b> ").Append(_controller.GetCurrentActivityPoints()).AppendLine();

            _builder.Append("<b>Nhiệm Vụ:</b>").AppendLine();
            var tasks = _controller.GetTasks();
            for (int i = 0; i < tasks.Count; i++)
            {
                var t = tasks[i];
                if (t == null) continue;
                int cur = _controller.GetTaskProgress(t.taskId);
                DailyTaskState state = _controller.GetTaskState(t.taskId);
                _builder.Append("• ").Append(t.taskTitle).Append(": ").Append(cur).Append('/').Append(t.targetProgress)
                    .Append(" (").Append(state).Append(')').AppendLine();
            }

            _builder.Append("<b>Rương Thưởng:</b> ");
            var chests = _controller.GetChestMilestones();
            for (int i = 0; i < chests.Count; i++)
            {
                var c = chests[i];
                if (c == null) continue;
                DailyChestState state = _controller.GetChestState(c.milestoneId);
                _builder.Append('[').Append(c.requiredPoints).Append(" pts: ").Append(state).Append("] ");
            }
            _builder.AppendLine();
            return _builder.ToString();
        }

        public void SimulateWinLevel()
        {
            _eventBus?.Publish(new LevelCompletedEvent { Level = 1, FirstTry = true, Difficulty = 0 });
        }

        public void SimulateUseBooster()
        {
            _eventBus?.Publish(new BoosterUsedEvent());
        }

        public void SimulateSortBalls()
        {
            _eventBus?.Publish(new BallSortedEvent { Count = 1 });
        }

        public void AddActivityPoints(int amount)
        {
            var save = _store?.Load<DailyTasksSaveData>(DailyTasksIds.ModuleId);
            if (save != null)
            {
                save.currentActivityPoints += amount;
                _store.Save(DailyTasksIds.ModuleId, save);
            }
        }

        public void CompleteAllTasks()
        {
            var tasks = _controller.GetTasks();
            for (int i = 0; i < tasks.Count; i++)
            {
                var t = tasks[i];
                if (t != null)
                    _controller.AddProgress(t.taskType, t.targetProgress);
            }
        }

        public void ClaimAllTasks()
        {
            var tasks = _controller.GetTasks();
            for (int i = 0; i < tasks.Count; i++)
            {
                var t = tasks[i];
                if (t != null && _controller.GetTaskState(t.taskId) == DailyTaskState.Claimable)
                    _controller.TryClaimTask(t.taskId);
            }
        }

        public void ClaimAllChests()
        {
            var chests = _controller.GetChestMilestones();
            for (int i = 0; i < chests.Count; i++)
            {
                var c = chests[i];
                if (c != null && _controller.GetChestState(c.milestoneId) == DailyChestState.Claimable)
                    _controller.TryClaimChest(c.milestoneId);
            }
        }

        public void OpenPopup()
        {
            EjectService<IGamePopup>.Value?.Show<DailyTasksPopup>();
        }

        public void SimulateNextDay()
        {
            var save = _store?.Load<DailyTasksSaveData>(DailyTasksIds.ModuleId);
            if (save != null)
            {
                save.lastResetUtcTicks -= TimeSpan.TicksPerDay + TimeSpan.TicksPerHour;
                _store.Save(DailyTasksIds.ModuleId, save);
                _controller.EnsureCurrentDay();
            }
        }

        public void ResetAll()
        {
            _controller.ForceResetDay();
        }
    }
}
