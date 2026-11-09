using System;
using System.Collections.Generic;
using BallSort.Gameplay.FloatingChest;
using Games.Core.Economy;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace BallSort.Tests.FloatingChest
{
    public class FloatingChestServiceTests
    {
        private sealed class FakeSaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _data = new();

            public T Load<T>(string moduleId) where T : class, new()
            {
                if (!_data.TryGetValue(moduleId, out string json))
                    return new T();
                return JsonUtility.FromJson<T>(json) ?? new T();
            }

            public void Save<T>(string moduleId, T data) where T : class
            {
                _data[moduleId] = JsonUtility.ToJson(data);
            }

            public bool Has(string moduleId) => _data.ContainsKey(moduleId);

            public void Clear(string moduleId) => _data.Remove(moduleId);
        }

        private sealed class FakeRewardGranter : IRewardGranter
        {
            public readonly List<RewardData> Granted = new();
            public string LastSource;

            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                LastSource = source;
                Granted.AddRange(rewards);
            }
        }

        [Test]
        public void InitialState_CanShowChest_IsTrue()
        {
            var service = new FloatingChestService();
            Assert.IsTrue(service.CanShowChest);
            Assert.IsTrue(service.IsReadyToClaim);
            Assert.IsFalse(service.IsCooldownActive);
            Assert.AreEqual(0, service.ClaimsToday);
            Assert.AreEqual(4, service.RemainingClaimsToday);
            Assert.AreEqual(0f, service.RemainingCooldownSeconds);
        }

        [Test]
        public void ClaimReward_ActivatesCooldown_AndDecrementsRemainingClaims()
        {
            DateTime time = new(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc);
            var store = new FakeSaveStore();
            var service = new FloatingChestService(store: store, nowUtcProvider: () => time);

            bool success = service.ClaimReward(new FloatingChestReward(FloatingChestRewardType.Coin, 200));

            Assert.IsTrue(success);
            Assert.AreEqual(1, service.ClaimsToday);
            Assert.AreEqual(3, service.RemainingClaimsToday);
            Assert.IsTrue(service.IsCooldownActive);
            Assert.Greater(service.RemainingCooldownSeconds, 175f);
            Assert.IsFalse(service.CanShowChest);
        }

        [Test]
        public void Cooldown_ExpiresAfterConfiguredDuration()
        {
            DateTime time = new(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc);
            var store = new FakeSaveStore();
            var service = new FloatingChestService(store: store, nowUtcProvider: () => time);

            service.ClaimReward(new FloatingChestReward(FloatingChestRewardType.Coin, 150));
            Assert.IsTrue(service.IsCooldownActive);

            time = time.AddSeconds(181);
            Assert.IsFalse(service.IsCooldownActive);
            Assert.AreEqual(0f, service.RemainingCooldownSeconds);
            Assert.IsTrue(service.CanShowChest);
        }

        [Test]
        public void MaxClaimsPerDay_BlocksFurtherClaims_WhenReached()
        {
            DateTime time = new(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc);
            var store = new FakeSaveStore();
            var service = new FloatingChestService(store: store, nowUtcProvider: () => time);

            for (int i = 0; i < 4; i++)
            {
                bool claimed = service.ClaimReward(new FloatingChestReward(FloatingChestRewardType.Coin, 100));
                Assert.IsTrue(claimed);
                time = time.AddSeconds(181);
            }

            Assert.AreEqual(4, service.ClaimsToday);
            Assert.AreEqual(0, service.RemainingClaimsToday);
            Assert.IsFalse(service.CanShowChest);

            bool extraClaim = service.ClaimReward(new FloatingChestReward(FloatingChestRewardType.Coin, 100));
            Assert.IsFalse(extraClaim);
        }

        [Test]
        public void NewDay_ResetsClaimsToday_ToZero()
        {
            DateTime time = new(2026, 11, 10, 23, 50, 0, DateTimeKind.Utc);
            var store = new FakeSaveStore();
            var service = new FloatingChestService(store: store, nowUtcProvider: () => time);

            service.ClaimReward(new FloatingChestReward(FloatingChestRewardType.Coin, 100));
            Assert.AreEqual(1, service.ClaimsToday);

            time = new DateTime(2026, 11, 11, 1, 0, 0, DateTimeKind.Utc);
            Assert.AreEqual(0, service.ClaimsToday);
            Assert.AreEqual(4, service.RemainingClaimsToday);
            Assert.IsTrue(service.CanShowChest);
        }

        [Test]
        public void RollReward_ReturnsValidReward_WithinConfiguredRanges()
        {
            var config = ScriptableObject.CreateInstance<FloatingChestConfig>();
            var service = new FloatingChestService(config: config);

            for (int i = 0; i < 50; i++)
            {
                var reward = service.RollReward();
                Assert.Greater(reward.amount, 0);

                if (reward.type == FloatingChestRewardType.Coin)
                {
                    Assert.GreaterOrEqual(reward.amount, 100);
                    Assert.LessOrEqual(reward.amount, 300);
                }
                else
                {
                    Assert.AreEqual(1, reward.amount);
                }
            }
        }

        [Test]
        public void ClaimReward_GrantsRewardViaGranter_WithCorrectItemAndSource()
        {
            DateTime time = new(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc);
            var granter = new FakeRewardGranter();
            var service = new FloatingChestService(granter: granter, nowUtcProvider: () => time);

            service.ClaimReward(new FloatingChestReward(FloatingChestRewardType.AddSlot, 1));

            Assert.AreEqual("HomeFloatingChest", granter.LastSource);
            Assert.AreEqual(1, granter.Granted.Count);
            Assert.AreEqual(ItemType.Booster3, granter.Granted[0].itemType);
            Assert.AreEqual(1, granter.Granted[0].amount);
        }

        [Test]
        public void TryClaimChestReward_RollsAndClaims_WhenAvailable()
        {
            DateTime time = new(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc);
            var store = new FakeSaveStore();
            var granter = new FakeRewardGranter();
            var service = new FloatingChestService(store: store, granter: granter, nowUtcProvider: () => time);

            bool result = service.TryClaimChestReward(out var reward);

            Assert.IsTrue(result);
            Assert.Greater(reward.amount, 0);
            Assert.AreEqual(1, service.ClaimsToday);
            Assert.IsTrue(service.IsCooldownActive);
            Assert.AreEqual(1, granter.Granted.Count);
        }
    }
}
