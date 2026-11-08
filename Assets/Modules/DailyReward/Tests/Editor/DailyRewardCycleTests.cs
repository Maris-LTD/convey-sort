using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyReward.Tests
{
    public class DailyRewardCycleTests
    {
        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();

            public int SaveCount { get; private set; }

            public T Load<T>(string moduleId) where T : class, new()
            {
                if (!_json.TryGetValue(moduleId, out string json))
                    return new T();

                return JsonUtility.FromJson<T>(json) ?? new T();
            }

            public void Save<T>(string moduleId, T data) where T : class
            {
                _json[moduleId] = JsonUtility.ToJson(data);
                SaveCount++;
            }

            public bool Has(string moduleId) => _json.ContainsKey(moduleId);

            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private MemorySaveStore _store;
        private DailyRewardConfig _config;
        private DateTime _nowUtc;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _config = ScriptableObject.CreateInstance<DailyRewardConfig>();
            var entries = new List<DailyRewardEntry>();
            for (int i = 0; i < 7; i++)
                entries.Add(new DailyRewardEntry { itemType = ItemType.Coin, amount = (i + 1) * 10 });
            _config.SetRewards(entries);
            _nowUtc = LocalTimeOfDay(0);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void NewPlayer_DayOneClaimable_RestLocked()
        {
            var controller = CreateController();

            Assert.AreEqual(7, controller.GetCycleDays());
            Assert.AreEqual(0, controller.GetCurrentDayIndex());
            Assert.AreEqual(DailyRewardDayState.Claimable, controller.GetDayState(0));
            Assert.IsTrue(controller.CanClaimToday());

            for (int day = 1; day < controller.GetCycleDays(); day++)
                Assert.AreEqual(DailyRewardDayState.Locked, controller.GetDayState(day));
        }

        [Test]
        public void SameLocalDay_SecondClaimRejected_ClaimedDaysUnchanged()
        {
            var controller = CreateController();

            Assert.IsTrue(controller.TryClaim());
            Assert.AreEqual(1, LoadSave().claimedDays);
            Assert.AreEqual(1, _store.SaveCount);

            Assert.IsFalse(controller.CanClaimToday());
            Assert.AreEqual(DailyRewardDayState.Claimed, controller.GetDayState(0));
            Assert.IsFalse(controller.TryClaim());
            Assert.AreEqual(1, LoadSave().claimedDays);
            Assert.AreEqual(1, _store.SaveCount);

            var reloaded = CreateController();
            Assert.IsFalse(reloaded.CanClaimToday());
            Assert.IsFalse(reloaded.TryClaim());
            Assert.AreEqual(1, LoadSave().claimedDays);
        }

        [Test]
        public void TryClaim_ReloadsSaveFromStore_IgnoresStaleRamState()
        {
            var first = CreateController();
            var secondWithStaleRam = CreateController();

            Assert.IsTrue(first.TryClaim());
            Assert.IsFalse(secondWithStaleRam.TryClaim());
            Assert.AreEqual(1, LoadSave().claimedDays);
            Assert.AreEqual(1, _store.SaveCount);
        }

        [Test]
        public void NextLocalDays_AdvanceThenResetAfterFullCycle()
        {
            var controller = CreateController();

            for (int day = 0; day < 7; day++)
            {
                _nowUtc = LocalTimeOfDay(day);

                Assert.AreEqual(day, controller.GetCurrentDayIndex());
                Assert.AreEqual(DailyRewardDayState.Claimable, controller.GetDayState(day));
                Assert.IsTrue(controller.CanClaimToday());
                Assert.IsTrue(controller.TryClaim());
                Assert.AreEqual(day + 1, LoadSave().claimedDays);
                Assert.AreEqual(DailyRewardDayState.Claimed, controller.GetDayState(day));
                Assert.IsFalse(controller.TryClaim());
            }

            Assert.AreEqual(7, LoadSave().claimedDays);
            long firstCycleStartTicks = LoadSave().cycleStartUtcTicks;

            _nowUtc = LocalTimeOfDay(7);

            Assert.IsTrue(controller.CanClaimToday());
            Assert.AreEqual(0, controller.GetCurrentDayIndex());
            Assert.AreEqual(DailyRewardDayState.Claimable, controller.GetDayState(0));
            Assert.AreEqual(DailyRewardDayState.Locked, controller.GetDayState(1));
            Assert.IsTrue(controller.TryClaim());

            DailyRewardSaveData save = LoadSave();
            Assert.AreEqual(1, save.claimedDays);
            Assert.Greater(save.cycleStartUtcTicks, firstCycleStartTicks);
            Assert.AreEqual(_nowUtc.Ticks, save.cycleStartUtcTicks);
            Assert.AreEqual(DailyRewardDayState.Claimed, controller.GetDayState(0));
        }

        [Test]
        public void ClockMovedBackwards_StaysClaimedForToday()
        {
            var controller = CreateController();
            _nowUtc = LocalTimeOfDay(4);

            Assert.IsTrue(controller.TryClaim());
            Assert.AreEqual(1, LoadSave().claimedDays);

            _nowUtc = LocalTimeOfDay(1);

            Assert.IsFalse(controller.CanClaimToday());
            Assert.IsFalse(controller.TryClaim());
            Assert.AreEqual(1, LoadSave().claimedDays);
            Assert.AreEqual(DailyRewardDayState.Claimed, controller.GetDayState(0));
        }

        private DailyRewardController CreateController() => new(_config, _store, () => _nowUtc);

        private DailyRewardSaveData LoadSave() => _store.Load<DailyRewardSaveData>(DailyRewardIds.ModuleId);

        private static DateTime LocalTimeOfDay(int dayOffset, int hour = 9)
        {
            DateTime baseLocal = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Local);
            return baseLocal.AddDays(dayOffset).AddHours(hour).ToUniversalTime();
        }
    }
}
