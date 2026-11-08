using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyTasks.Tests
{
    public class DailyTasksCycleTests
    {
        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();

            public T Load<T>(string moduleId) where T : class, new()
            {
                if (!_json.TryGetValue(moduleId, out string json))
                    return new T();
                return JsonUtility.FromJson<T>(json) ?? new T();
            }

            public void Save<T>(string moduleId, T data) where T : class
            {
                _json[moduleId] = JsonUtility.ToJson(data);
            }

            public bool Has(string moduleId) => _json.ContainsKey(moduleId);

            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private MemorySaveStore _store;
        private DailyTasksConfig _config;
        private DateTime _nowUtc;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _config = ScriptableObject.CreateInstance<DailyTasksConfig>();
            _config.SetStartAtLevel(3);

            _config.SetTasks(new List<DailyTaskConfigEntry>
            {
                CreateTask("task_win_3", DailyTaskType.WinLevels, 3, 20),
                CreateTask("task_use_boosters", DailyTaskType.UseBoosters, 2, 15),
                CreateTask("task_sort_balls", DailyTaskType.SortBalls, 40, 25)
            });

            _config.SetChestMilestones(new List<DailyChestMilestone>
            {
                new() { milestoneId = "chest_tier_1", requiredPoints = 20 },
                new() { milestoneId = "chest_tier_2", requiredPoints = 50 }
            });

            _nowUtc = LocalTimeOfDay(0, 9);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void NewPlayer_InitializesToday_TasksInProgressOrLocked_ChestsLocked()
        {
            var controller = CreateController();

            Assert.AreEqual(3, controller.GetStartAtLevel());
            Assert.IsFalse(controller.IsFeatureUnlocked(2));
            Assert.IsTrue(controller.IsFeatureUnlocked(3));
            Assert.AreEqual(0, controller.GetCurrentActivityPoints());
            Assert.AreEqual(_nowUtc.Ticks, controller.GetLastResetUtcTicks());

            Assert.AreEqual(DailyTaskState.Locked, controller.GetTaskState("task_win_3", 2));
            Assert.AreEqual(DailyTaskState.InProgress, controller.GetTaskState("task_win_3", 3));
            Assert.AreEqual(0, controller.GetTaskProgress("task_win_3"));

            Assert.AreEqual(DailyChestState.Locked, controller.GetChestState("chest_tier_1"));
            Assert.AreEqual(DailyChestState.Locked, controller.GetChestState("chest_tier_2"));
        }

        [Test]
        public void ReadStates_FromSaveStore_ReflectsClaimableAndClaimed()
        {
            var save = new DailyTasksSaveData
            {
                lastResetUtcTicks = _nowUtc.Ticks,
                currentActivityPoints = 30,
                tasks = new List<TaskProgressSaveData>
                {
                    new() { taskId = "task_win_3", currentProgress = 3, isClaimed = false },
                    new() { taskId = "task_use_boosters", currentProgress = 2, isClaimed = true },
                    new() { taskId = "task_sort_balls", currentProgress = 10, isClaimed = false }
                },
                claimedMilestoneIds = new List<string> { "chest_tier_1" }
            };
            _store.Save(DailyTasksIds.ModuleId, save);

            var controller = CreateController();

            Assert.AreEqual(30, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_win_3", 3));
            Assert.AreEqual(DailyTaskState.Claimed, controller.GetTaskState("task_use_boosters", 3));
            Assert.AreEqual(DailyTaskState.InProgress, controller.GetTaskState("task_sort_balls", 3));
            Assert.AreEqual(10, controller.GetTaskProgress("task_sort_balls"));

            Assert.AreEqual(DailyChestState.Claimed, controller.GetChestState("chest_tier_1"));
            Assert.AreEqual(DailyChestState.Locked, controller.GetChestState("chest_tier_2"));
        }

        [Test]
        public void NextLocalDay_AutomaticallyResetsProgressPointsAndChests()
        {
            var save = new DailyTasksSaveData
            {
                lastResetUtcTicks = _nowUtc.Ticks,
                currentActivityPoints = 60,
                tasks = new List<TaskProgressSaveData>
                {
                    new() { taskId = "task_win_3", currentProgress = 3, isClaimed = true },
                    new() { taskId = "task_use_boosters", currentProgress = 2, isClaimed = true }
                },
                claimedMilestoneIds = new List<string> { "chest_tier_1", "chest_tier_2" }
            };
            _store.Save(DailyTasksIds.ModuleId, save);

            var controller = CreateController();
            Assert.AreEqual(60, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyChestState.Claimed, controller.GetChestState("chest_tier_1"));

            _nowUtc = LocalTimeOfDay(1, 8);
            controller.EnsureCurrentDay();

            Assert.AreEqual(0, controller.GetCurrentActivityPoints());
            Assert.AreEqual(_nowUtc.Ticks, controller.GetLastResetUtcTicks());
            Assert.AreEqual(DailyTaskState.InProgress, controller.GetTaskState("task_win_3", 3));
            Assert.AreEqual(0, controller.GetTaskProgress("task_win_3"));
            Assert.AreEqual(DailyChestState.Locked, controller.GetChestState("chest_tier_1"));
            Assert.AreEqual(DailyChestState.Locked, controller.GetChestState("chest_tier_2"));

            DailyTasksSaveData updatedSave = _store.Load<DailyTasksSaveData>(DailyTasksIds.ModuleId);
            Assert.AreEqual(0, updatedSave.currentActivityPoints);
            Assert.AreEqual(0, updatedSave.tasks.Count);
            Assert.AreEqual(0, updatedSave.claimedMilestoneIds.Count);
        }

        [Test]
        public void ClockMovedBackwards_RetainsProgressAndClaimedStates()
        {
            _nowUtc = LocalTimeOfDay(3, 10);
            var save = new DailyTasksSaveData
            {
                lastResetUtcTicks = _nowUtc.Ticks,
                currentActivityPoints = 50,
                tasks = new List<TaskProgressSaveData>
                {
                    new() { taskId = "task_win_3", currentProgress = 3, isClaimed = true }
                },
                claimedMilestoneIds = new List<string> { "chest_tier_1" }
            };
            _store.Save(DailyTasksIds.ModuleId, save);

            var controller = CreateController();
            Assert.AreEqual(50, controller.GetCurrentActivityPoints());

            _nowUtc = LocalTimeOfDay(1, 9);
            controller.EnsureCurrentDay();

            Assert.AreEqual(50, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyTaskState.Claimed, controller.GetTaskState("task_win_3", 3));
            Assert.AreEqual(DailyChestState.Claimed, controller.GetChestState("chest_tier_1"));
        }

        [Test]
        public void SameLocalDay_DifferentHours_DoesNotReset()
        {
            _nowUtc = LocalTimeOfDay(0, 8);
            var controller = CreateController();

            var save = new DailyTasksSaveData
            {
                lastResetUtcTicks = _nowUtc.Ticks,
                currentActivityPoints = 25,
                tasks = new List<TaskProgressSaveData>
                {
                    new() { taskId = "task_win_3", currentProgress = 2, isClaimed = false }
                },
                claimedMilestoneIds = new List<string>()
            };
            _store.Save(DailyTasksIds.ModuleId, save);

            _nowUtc = LocalTimeOfDay(0, 22);
            controller.EnsureCurrentDay();

            Assert.AreEqual(25, controller.GetCurrentActivityPoints());
            Assert.AreEqual(2, controller.GetTaskProgress("task_win_3"));
            Assert.AreEqual(DailyChestState.Claimable, controller.GetChestState("chest_tier_1"));
        }

        private DailyTasksController CreateController() => new(_config, _store, () => _nowUtc);

        private static DailyTaskConfigEntry CreateTask(string id, DailyTaskType type, int target, int points) => new()
        {
            taskId = id,
            taskType = type,
            taskTitle = id,
            targetProgress = target,
            activityPoints = points,
            reward = new DailyTaskReward { itemType = ItemType.Coin, amount = 10 }
        };

        private static DateTime LocalTimeOfDay(int dayOffset, int hour = 9)
        {
            DateTime baseLocal = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Local);
            return baseLocal.AddDays(dayOffset).AddHours(hour).ToUniversalTime();
        }
    }
}
