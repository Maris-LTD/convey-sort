using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Events;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyTasks.Tests
{
    public class DailyTasksWatchAdTaskTests
    {
        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();
            public T Load<T>(string moduleId) where T : class, new() =>
                _json.TryGetValue(moduleId, out string s) ? JsonUtility.FromJson<T>(s) ?? new T() : new T();
            public void Save<T>(string moduleId, T data) where T : class => _json[moduleId] = JsonUtility.ToJson(data);
            public bool Has(string moduleId) => _json.ContainsKey(moduleId);
            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private sealed class FakeRewardGranter : IRewardGranter
        {
            public readonly List<List<RewardData>> Grants = new();
            public readonly List<string> Sources = new();
            public int Coins { get; private set; }

            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                var batch = new List<RewardData>(rewards);
                Grants.Add(batch);
                Sources.Add(source);
                for (int i = 0; i < batch.Count; i++)
                {
                    if (batch[i].itemType == ItemType.Coin)
                        Coins += batch[i].amount;
                }
            }
        }

        private sealed class TestEventBus : IEventBus
        {
            private readonly Dictionary<Type, Delegate> _handlers = new();
            public void Publish<T>(T evt) where T : struct
            {
                if (_handlers.TryGetValue(typeof(T), out Delegate d))
                    ((Action<T>)d)?.Invoke(evt);
            }
            public void Subscribe<T>(Action<T> handler) where T : struct
            {
                var t = typeof(T);
                _handlers[t] = _handlers.TryGetValue(t, out Delegate d) ? Delegate.Combine(d, handler) : handler;
            }
            public void Unsubscribe<T>(Action<T> handler) where T : struct
            {
                var t = typeof(T);
                if (_handlers.TryGetValue(t, out Delegate d))
                {
                    var r = Delegate.Remove(d, handler);
                    if (r == null) _handlers.Remove(t); else _handlers[t] = r;
                }
            }
            public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct
            {
                Subscribe(listener);
                return new Sub(() => Unsubscribe(listener));
            }
            public void Clear() => _handlers.Clear();
            private sealed class Sub : IDisposable
            {
                private Action _a;
                public Sub(Action a) => _a = a;
                public void Dispose() { _a?.Invoke(); _a = null; }
            }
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
                CreateTask("task_watch_ad", DailyTaskType.WatchAd, "Watch 2 Ads", 2, 20, ItemType.Coin, 50),
                CreateTask("task_win", DailyTaskType.WinLevels, "Win 1 Level", 1, 15, ItemType.Coin, 50)
            });
            _config.SetChestMilestones(new List<DailyChestMilestone>
            {
                new() { milestoneId = "chest_1", requiredPoints = 20, reward = new DailyTaskReward { itemType = ItemType.Coin, amount = 100 } }
            });
            _nowUtc = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void RewardAdCompletedEvent_IncrementsWatchAdProgress_AndClampsToTarget()
        {
            var controller = CreateController();
            Assert.AreEqual(0, controller.GetTaskProgress("task_watch_ad"));
            Assert.AreEqual(DailyTaskState.InProgress, controller.GetTaskState("task_watch_ad"));

            _eventBus.Publish(new RewardAdCompletedEvent { Placement = "Victoryx2" });
            Assert.AreEqual(1, controller.GetTaskProgress("task_watch_ad"));
            Assert.AreEqual(DailyTaskState.InProgress, controller.GetTaskState("task_watch_ad"));

            _eventBus.Publish(new RewardAdCompletedEvent { Placement = "AddSlot" });
            Assert.AreEqual(2, controller.GetTaskProgress("task_watch_ad"));
            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_watch_ad"));

            _eventBus.Publish(new RewardAdCompletedEvent { Placement = "DailyRewardDouble" });
            Assert.AreEqual(2, controller.GetTaskProgress("task_watch_ad"));
        }

        [Test]
        public void UnrelatedOrFailedAd_DoesNotIncrementWatchAdProgress()
        {
            var controller = CreateController();
            Assert.AreEqual(0, controller.GetTaskProgress("task_watch_ad"));

            _eventBus.Publish(new LevelCompletedEvent());
            _eventBus.Publish(new BoosterUsedEvent());

            Assert.AreEqual(0, controller.GetTaskProgress("task_watch_ad"));
            Assert.AreEqual(DailyTaskState.InProgress, controller.GetTaskState("task_watch_ad"));
            Assert.AreEqual(1, controller.GetTaskProgress("task_win"));
        }

        [Test]
        public void ClaimWatchAdTask_GrantsReward_IncrementsActivityPoints_AndUnlocksChest()
        {
            var controller = CreateController();
            _eventBus.Publish(new RewardAdCompletedEvent { Placement = "PlayOnContinue" });
            _eventBus.Publish(new RewardAdCompletedEvent { Placement = "FlyChest" });

            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_watch_ad"));
            Assert.AreEqual(0, controller.GetCurrentActivityPoints());
            Assert.AreEqual(DailyChestState.Locked, controller.GetChestState("chest_1"));

            bool claimed = controller.TryClaimTask("task_watch_ad");
            Assert.IsTrue(claimed);
            Assert.AreEqual(DailyTaskState.Claimed, controller.GetTaskState("task_watch_ad"));
            Assert.AreEqual(20, controller.GetCurrentActivityPoints());
            Assert.AreEqual(50, _granter.Coins);
            Assert.AreEqual(DailyChestState.Claimable, controller.GetChestState("chest_1"));

            Assert.IsFalse(controller.TryClaimTask("task_watch_ad"));
        }

        [Test]
        public void TrackProgress_DirectCall_IncrementsWatchAdProgress()
        {
            var controller = CreateController();
            bool changed = controller.TrackProgress(DailyTaskType.WatchAd, 1);
            Assert.IsTrue(changed);
            Assert.AreEqual(1, controller.GetTaskProgress("task_watch_ad"));

            bool second = controller.TrackProgress(DailyTaskType.WatchAd, 1);
            Assert.IsTrue(second);
            Assert.AreEqual(2, controller.GetTaskProgress("task_watch_ad"));
            Assert.AreEqual(DailyTaskState.Claimable, controller.GetTaskState("task_watch_ad"));

            bool third = controller.TrackProgress(DailyTaskType.WatchAd, 1);
            Assert.IsFalse(third);
            Assert.AreEqual(2, controller.GetTaskProgress("task_watch_ad"));
        }

        private DailyTasksController CreateController() => new(_config, _store, () => _nowUtc, _granter, _eventBus);

        private static DailyTaskConfigEntry CreateTask(string id, DailyTaskType type, string title, int target, int points, ItemType item, int amount) => new()
        {
            taskId = id,
            taskType = type,
            taskTitle = title,
            targetProgress = target,
            activityPoints = points,
            reward = new DailyTaskReward { itemType = item, amount = amount }
        };
    }
}
