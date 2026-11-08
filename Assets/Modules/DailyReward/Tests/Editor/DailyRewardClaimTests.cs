using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyReward.Tests
{
    public class DailyRewardClaimTests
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

        private sealed class FakeRewardGranter : IRewardGranter
        {
            public readonly List<List<RewardData>> Grants = new();
            public readonly List<string> Sources = new();

            public int Coins { get; private set; }
            public int AddSlotCount { get; private set; }
            public int RemoveColorCount { get; private set; }

            public Action OnGrant { get; set; }

            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                OnGrant?.Invoke();

                var batch = new List<RewardData>(rewards);
                Grants.Add(batch);
                Sources.Add(source);

                for (int i = 0; i < batch.Count; i++)
                {
                    RewardData reward = batch[i];
                    switch (reward.itemType)
                    {
                        case ItemType.Coin:
                            Coins += reward.amount;
                            break;
                        case ItemType.Booster3:
                            AddSlotCount += reward.amount;
                            break;
                        case ItemType.Booster4:
                            RemoveColorCount += reward.amount;
                            break;
                    }
                }
            }
        }

        private MemorySaveStore _store;
        private FakeRewardGranter _granter;
        private DailyRewardConfig _config;
        private DateTime _nowUtc;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _granter = new FakeRewardGranter();
            _config = ScriptableObject.CreateInstance<DailyRewardConfig>();
            _config.SetRewards(new[]
            {
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 50 },
                new DailyRewardEntry { itemType = ItemType.Booster3, amount = 1 },
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 100 },
                new DailyRewardEntry { itemType = ItemType.Booster4, amount = 2 },
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 150 },
                new DailyRewardEntry { itemType = ItemType.Booster3, amount = 3 },
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 300 },
            });
            _nowUtc = LocalTimeOfDay(0);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void ClaimOnClaimableDay_GrantsExpectedRewardOnce_AndIncrementsClaimedDays()
        {
            var controller = CreateController();

            Assert.IsTrue(controller.TryClaim());
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(DailyRewardIds.Source, _granter.Sources[0]);
            Assert.AreEqual(1, _granter.Grants[0].Count);
            Assert.AreEqual(ItemType.Coin, _granter.Grants[0][0].itemType);
            Assert.AreEqual(50, _granter.Grants[0][0].amount);
            Assert.AreEqual(50, _granter.Coins);
            Assert.AreEqual(1, LoadSave().claimedDays);

            _nowUtc = LocalTimeOfDay(1);

            Assert.IsTrue(controller.TryClaim());
            Assert.AreEqual(2, _granter.Grants.Count);
            Assert.AreEqual(DailyRewardIds.Source, _granter.Sources[1]);
            Assert.AreEqual(ItemType.Booster3, _granter.Grants[1][0].itemType);
            Assert.AreEqual(1, _granter.Grants[1][0].amount);
            Assert.AreEqual(1, _granter.AddSlotCount);
            Assert.AreEqual(2, LoadSave().claimedDays);
        }

        [Test]
        public void SecondClaimSameDay_DoesNotGrant_CoinsAndBoostersUnchanged()
        {
            var controller = CreateController();

            Assert.IsTrue(controller.TryClaim());
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(50, _granter.Coins);
            Assert.AreEqual(0, _granter.AddSlotCount);

            Assert.IsFalse(controller.TryClaim());
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(50, _granter.Coins);
            Assert.AreEqual(0, _granter.AddSlotCount);
            Assert.AreEqual(1, LoadSave().claimedDays);

            var secondInstance = CreateController();
            Assert.IsFalse(secondInstance.TryClaim());
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(50, _granter.Coins);
            Assert.AreEqual(1, LoadSave().claimedDays);
        }

        [Test]
        public void SavePersistedBeforeGrant_AndGrantExceptionIsSwallowed()
        {
            int saveCountDuringGrant = 0;
            DailyRewardSaveData saveDuringGrant = null;

            _granter.OnGrant = () =>
            {
                saveCountDuringGrant = _store.SaveCount;
                saveDuringGrant = LoadSave();
                throw new InvalidOperationException("Simulated UI listener failure");
            };

            var controller = CreateController();

            bool claimed = false;
            Assert.DoesNotThrow(() => claimed = controller.TryClaim());
            Assert.IsTrue(claimed);

            Assert.AreEqual(1, saveCountDuringGrant);
            Assert.IsNotNull(saveDuringGrant);
            Assert.AreEqual(1, saveDuringGrant.claimedDays);
            Assert.AreEqual(_nowUtc.Ticks, saveDuringGrant.lastClaimUtcTicks);

            Assert.IsFalse(controller.CanClaimToday());
            Assert.AreEqual(DailyRewardDayState.Claimed, controller.GetDayState(0));
            Assert.IsFalse(controller.TryClaim());
        }

        [Test]
        public void MissingOrInvalidRewardConfig_ReturnsFalse_NoSaveNoGrantNoCrash()
        {
            _config.SetRewards(Array.Empty<DailyRewardEntry>());
            var controllerEmpty = CreateController();

            Assert.IsFalse(controllerEmpty.TryClaim());
            Assert.AreEqual(0, _granter.Grants.Count);
            Assert.AreEqual(0, _store.SaveCount);
            Assert.AreEqual(0, LoadSave().claimedDays);

            _config.SetRewards(new DailyRewardEntry[] { null });
            var controllerNullEntry = CreateController();

            Assert.IsFalse(controllerNullEntry.TryClaim());
            Assert.AreEqual(0, _granter.Grants.Count);
            Assert.AreEqual(0, _store.SaveCount);

            _config.SetRewards(new[] { new DailyRewardEntry { itemType = ItemType.Coin, amount = 0 } });
            var controllerZeroAmount = CreateController();

            Assert.IsFalse(controllerZeroAmount.TryClaim());
            Assert.AreEqual(0, _granter.Grants.Count);
            Assert.AreEqual(0, _store.SaveCount);

            _config.SetRewards(new[] { new DailyRewardEntry { itemType = (ItemType)999, amount = 10 } });
            var controllerInvalidItem = CreateController();

            Assert.IsFalse(controllerInvalidItem.TryClaim());
            Assert.AreEqual(0, _granter.Grants.Count);
            Assert.AreEqual(0, _store.SaveCount);
        }

        private DailyRewardController CreateController() => new(_config, _store, () => _nowUtc, _granter);

        private DailyRewardSaveData LoadSave() => _store.Load<DailyRewardSaveData>(DailyRewardIds.ModuleId);

        private static DateTime LocalTimeOfDay(int dayOffset, int hour = 9)
        {
            DateTime baseLocal = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Local);
            return baseLocal.AddDays(dayOffset).AddHours(hour).ToUniversalTime();
        }
    }
}
