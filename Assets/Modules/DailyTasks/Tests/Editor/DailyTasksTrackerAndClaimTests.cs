using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Events;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyTasks.Tests
{
    public class DailyTasksTrackerAndClaimTests
    {
        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();
            public int SaveCount { get; private set; }
            public T Load<T>(string moduleId) where T : class, new() => _json.TryGetValue(moduleId, out string s) ? JsonUtility.FromJson<T>(s) ?? new T() : new T();
            public void Save<T>(string moduleId, T data) where T : class { _json[moduleId] = JsonUtility.ToJson(data); SaveCount++; }
            public bool Has(string moduleId) => _json.ContainsKey(moduleId);
            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private sealed class FakeRewardGranter : IRewardGranter
        {
            public readonly List<List<RewardData>> Grants = new();
            public readonly List<string> Sources = new();
            public int Coins { get; private set; }
            public int Booster4Count { get; private set; }
            public Action OnGrant { get; set; }

            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                OnGrant?.Invoke();
                var batch = new List<RewardData>(rewards);
                Grants.Add(batch);
                Sources.Add(source);
                for (int i = 0; i < batch.Count; i++)
                {
                    if (batch[i].itemType == ItemType.Coin) Coins += batch[i].amount;
                    if (batch[i].itemType == ItemType.Booster4) Booster4Count += batch[i].amount;
                }
            }
        }

        private sealed class TestEventBus : IEventBus
        {
            private readonly Dictionary<Type, Delegate> _handlers = new();
            public void Publish<T>(T evt) where T : struct { if (_handlers.TryGetValue(typeof(T), out Delegate d)) ((Action<T>)d)?.Invoke(evt); }
            public void Subscribe<T>(Action<T> handler) where T : struct
            {
                var t = typeof(T);
                _handlers[t] = _handlers.TryGetValue(t, out Delegate d) ? Delegate.Combine(d, handler) : handler;
            }
            public void Unsubscribe<T>(Action<T> handler) where T : struct
            {
                var t = typeof(T);
                if (_handlers.TryGetValue(t, out Delegate d)) { var r = Delegate.Remove(d, handler); if (r == null) _handlers.Remove(t); else _handlers[t] = r; }
            }
            public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct { Subscribe(listener); return new Sub(() => Unsubscribe(listener)); }
            public void Clear() => _handlers.Clear();
            private sealed class Sub : IDisposable { private Action _a; public Sub(Action a) => _a = a; public void Dispose() { _a?.Invoke(); _a = null; } }
        }

        private MemorySaveStore _store;
        private FakeRewardGranter _granter;
        private TestEventBus _eventBus;
        private DailyTasksConfig _config;
        private DateTime _nowUtc;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _granter = new FakeRewardGranter();
            _eventBus = new TestEventBus();
            _config = ScriptableObject.CreateInstance<DailyTasksConfig>();
            _config.SetTasks(new List<DailyTaskConfigEntry>
            {
                CreateTask("task_win", DailyTaskType.WinLevels, 2, 15, ItemType.Coin, 50),
                CreateTask("task_booster", DailyTaskType.UseBoosters, 1, 10, ItemType.Coin, 20),
                CreateTask("task_sort", DailyTaskType.SortBalls, 5, 20, ItemType.Coin, 100)
            });
            _config.SetChestMilestones(new List<DailyChestMilestone>
            {
                new() { milestoneId = "chest_1", requiredPoints = 25, reward = new DailyTaskReward { itemType = ItemType.Coin, amount = 200 } },
                new() { milestoneId = "chest_2", requiredPoints = 45, reward = new DailyTaskReward { itemType = ItemType.Booster4, amount = 2 } }
            });
            _nowUtc = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_config);

        [Test]
        public void Tracking_Events_IncrementTaskProgress_ClampedAtTarget_AndPersisted()
        {
            var controller = CreateController();
            _eventBus.Publish(new LevelCompletedEvent());
            _eventBus.Publish(new LevelCompletedEvent());
            _eventBus.Publish(new LevelCompletedEvent());
            Assert.AreEqual(2, controller.GetTaskProgress("task_win"));
            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_win"));

            _eventBus.Publish(new BoosterUsedEvent());
            Assert.AreEqual(1, controller.GetTaskProgress("task_booster"));
            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_booster"));

            _eventBus.Publish(new BallSortedEvent { Count = 3 });
            _eventBus.Publish(new BallSortedEvent { Count = 4 });
            Assert.AreEqual(5, controller.GetTaskProgress("task_sort"));
            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_sort"));

            var saved = _store.Load<DailyTasksSaveData>(DailyTasksIds.ModuleId);
            Assert.AreEqual(3, saved.tasks.Count);
        }

        [Test]
        public void TryClaimTask_GrantsOnce_AddsPoints_MarksClaimed_AndPreventsDuplicateClaim()
        {
            var controller = CreateController();
            _eventBus.Publish(new LevelCompletedEvent());
            _eventBus.Publish(new LevelCompletedEvent());

            Assert.IsTrue(controller.TryClaimTask(0));
            Assert.AreEqual(15, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyTaskState.Claimed, controller.GetTaskState("task_win"));
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(DailyTasksIds.Source, _granter.Sources[0]);
            Assert.AreEqual(50, _granter.Coins);

            Assert.IsFalse(controller.TryClaimTask(0));
            Assert.IsFalse(controller.TryClaimTask("task_win"));
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(15, controller.GetCurrentActivityPoints());
        }

        [Test]
        public void TryClaimTask_UnmetProgress_ReturnsFalse_DoesNotGrant()
        {
            var controller = CreateController();
            Assert.IsFalse(controller.TryClaimTask(0));
            Assert.IsFalse(controller.TryClaimTask("task_win"));
            Assert.AreEqual(0, controller.GetCurrentActivityPoints());
            Assert.AreEqual(0, _granter.Grants.Count);
        }

        [Test]
        public void TryClaimChest_GrantsOnce_MarksClaimed_AndPreventsDuplicateClaim()
        {
            var controller = CreateController();
            _eventBus.Publish(new LevelCompletedEvent());
            _eventBus.Publish(new LevelCompletedEvent());
            _eventBus.Publish(new BoosterUsedEvent());
            _eventBus.Publish(new BallSortedEvent { Count = 5 });

            Assert.IsFalse(controller.TryClaimChest(0));
            Assert.IsFalse(controller.TryClaimChest("chest_1"));

            Assert.IsTrue(controller.TryClaimTask("task_win"));
            Assert.IsTrue(controller.TryClaimTask("task_booster"));
            Assert.AreEqual(70, _granter.Coins);
            Assert.AreEqual(25, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyChestState.Claimable, controller.GetChestState("chest_1"));

            Assert.IsTrue(controller.TryClaimChest(0));
            Assert.AreEqual(DailyChestState.Claimed, controller.GetChestState("chest_1"));
            Assert.AreEqual(270, _granter.Coins);

            Assert.IsFalse(controller.TryClaimChest(0));
            Assert.IsFalse(controller.TryClaimChest("chest_1"));

            Assert.IsFalse(controller.TryClaimChest(1));
            Assert.IsTrue(controller.TryClaimTask("task_sort"));
            Assert.AreEqual(370, _granter.Coins);
            Assert.AreEqual(45, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyChestState.Claimable, controller.GetChestState("chest_2"));

            Assert.IsTrue(controller.TryClaimChest(1));
            Assert.AreEqual(DailyChestState.Claimed, controller.GetChestState("chest_2"));
            Assert.AreEqual(2, _granter.Booster4Count);
        }

        [Test]
        public void SavePersistedBeforeGrant_AndGrantExceptionSwallowed()
        {
            int saveCountDuringGrant = 0;
            _granter.OnGrant = () =>
            {
                saveCountDuringGrant = _store.SaveCount;
                throw new InvalidOperationException("Simulated error");
            };

            var controller = CreateController();
            _eventBus.Publish(new BoosterUsedEvent());

            bool taskClaimed = false;
            Assert.DoesNotThrow(() => taskClaimed = controller.TryClaimTask(1));
            Assert.IsTrue(taskClaimed);
            Assert.Greater(saveCountDuringGrant, 0);
            Assert.AreEqual(DailyTaskState.Claimed, controller.GetTaskState("task_booster"));
            Assert.IsFalse(controller.TryClaimTask(1));

            var saved = _store.Load<DailyTasksSaveData>(DailyTasksIds.ModuleId);
            saved.currentActivityPoints = 25;
            _store.Save(DailyTasksIds.ModuleId, saved);

            bool chestClaimed = false;
            Assert.DoesNotThrow(() => chestClaimed = controller.TryClaimChest(0));
            Assert.IsTrue(chestClaimed);
            Assert.AreEqual(DailyChestState.Claimed, controller.GetChestState("chest_1"));
            Assert.IsFalse(controller.TryClaimChest(0));
        }

        [Test]
        public void Tracker_AlreadyClaimedTask_DoesNotIncrementProgress()
        {
            var controller = CreateController();
            _eventBus.Publish(new BoosterUsedEvent());
            Assert.IsTrue(controller.TryClaimTask(1));

            _eventBus.Publish(new BoosterUsedEvent());
            Assert.AreEqual(1, controller.GetTaskProgress("task_booster"));
            Assert.AreEqual(DailyTaskState.Claimed, controller.GetTaskState("task_booster"));
        }

        private DailyTasksController CreateController() => new(_config, _store, () => _nowUtc, _granter, _eventBus);

        private static DailyTaskConfigEntry CreateTask(string id, DailyTaskType type, int target, int points, ItemType item, int amount) => new()
        {
            taskId = id,
            taskType = type,
            taskTitle = id,
            targetProgress = target,
            activityPoints = points,
            reward = new DailyTaskReward { itemType = item, amount = amount }
        };
    }
}
