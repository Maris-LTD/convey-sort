using System;
using System.Collections.Generic;
using System.Reflection;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyReward.Tests
{
    public class DailyRewardPopupTests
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

        private sealed class CountingGranter : IRewardGranter
        {
            public int GrantCount { get; private set; }

            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                GrantCount++;
            }
        }

        private MemorySaveStore _store;
        private CountingGranter _granter;
        private DailyRewardConfig _config;
        private readonly List<Texture2D> _textures = new();
        private readonly List<Sprite> _sprites = new();
        private DailyRewardPopup _instance;
        private DateTime _nowUtc;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _granter = new CountingGranter();
            _config = ScriptableObject.CreateInstance<DailyRewardConfig>();
            _nowUtc = LocalTimeOfDay(0);

            var entries = new List<DailyRewardEntry>(7);
            for (int i = 0; i < 7; i++)
            {
                var tex = new Texture2D(4, 4);
                var spr = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
                _textures.Add(tex);
                _sprites.Add(spr);

                entries.Add(new DailyRewardEntry
                {
                    itemType = i % 2 == 0 ? ItemType.Coin : ItemType.Booster3,
                    amount = (i + 1) * 25,
                    icon = spr,
                    rewardName = $"Reward_{i + 1}"
                });
            }

            _config.SetRewards(entries);
        }

        [TearDown]
        public void TearDown()
        {
            EjectService<IDailyRewardController>.Unregister();

            if (_instance != null)
                UnityEngine.Object.DestroyImmediate(_instance.gameObject);

            if (_config != null)
                UnityEngine.Object.DestroyImmediate(_config);

            for (int i = 0; i < _sprites.Count; i++)
            {
                if (_sprites[i] != null)
                    UnityEngine.Object.DestroyImmediate(_sprites[i]);
            }
            _sprites.Clear();

            for (int i = 0; i < _textures.Count; i++)
            {
                if (_textures[i] != null)
                    UnityEngine.Object.DestroyImmediate(_textures[i]);
            }
            _textures.Clear();
        }

        [Test]
        public void PopupPathAttribute_MatchesResourcesPrefab_AndPrefabHasValidWiring()
        {
            var attr = typeof(DailyRewardPopup).GetCustomAttribute<PopupPathAttribute>();
            Assert.IsNotNull(attr);
            Assert.AreEqual("DailyReward/DailyRewardPopup", attr.Path);

            var prefab = Resources.Load<DailyRewardPopup>(attr.Path);
            Assert.IsNotNull(prefab);
            Assert.IsNotNull(prefab.ClaimButton);
            Assert.IsNotNull(prefab.ComeBackTomorrowText);
            Assert.AreEqual(7, prefab.Items.Count);

            for (int i = 0; i < prefab.Items.Count; i++)
                Assert.IsNotNull(prefab.Items[i]);

            var configAsset = Resources.Load<DailyRewardConfig>("DailyReward/DailyRewardConfig");
            Assert.IsNotNull(configAsset);
            Assert.AreEqual(7, configAsset.CycleDays);
            Assert.AreEqual(7, configAsset.Rewards.Count);
        }

        [Test]
        public void Refresh_DisplaysSevenDays_WithClaimedClaimableLockedStatesAndConfigData()
        {
            var controller = CreateController();
            Assert.IsTrue(controller.TryClaim());
            _nowUtc = LocalTimeOfDay(1);
            Assert.IsTrue(controller.TryClaim());
            _nowUtc = LocalTimeOfDay(2);

            EjectService<IDailyRewardController>.Register(controller);

            var prefab = Resources.Load<DailyRewardPopup>("DailyReward/DailyRewardPopup");
            _instance = UnityEngine.Object.Instantiate(prefab);
            _instance.Init();

            Assert.AreEqual(7, _instance.Items.Count);
            Assert.IsTrue(_instance.ClaimButton.interactable);

            for (int i = 0; i < 7; i++)
            {
                DailyRewardItem item = _instance.Items[i];
                Assert.IsTrue(item.gameObject.activeSelf);
                Assert.AreEqual(i + 1, item.Day);
                Assert.AreEqual($"Day {i + 1}", item.DayText);
                Assert.AreEqual(_sprites[i], item.Icon);
                Assert.AreEqual(((i + 1) * 25).ToString(), item.AmountText);
                Assert.AreEqual($"Reward_{i + 1}", item.NameText);

                DailyRewardDayState expectedState = i < 2
                    ? DailyRewardDayState.Claimed
                    : i == 2
                        ? DailyRewardDayState.Claimable
                        : DailyRewardDayState.Locked;

                Assert.AreEqual(expectedState, item.State);
            }
        }

        [Test]
        public void ClaimButton_ClaimsOnce_UpdatesStatesToClaimed_DisablesButton_AndStaysOpen()
        {
            var controller = CreateController();
            EjectService<IDailyRewardController>.Register(controller);

            var prefab = Resources.Load<DailyRewardPopup>("DailyReward/DailyRewardPopup");
            _instance = UnityEngine.Object.Instantiate(prefab);
            _instance.gameObject.SetActive(true);
            _instance.Init();

            Assert.IsTrue(_instance.ClaimButton.interactable);
            Assert.IsTrue(_instance.ClaimButton.gameObject.activeSelf);
            Assert.IsFalse(_instance.ComeBackTomorrowText.gameObject.activeSelf);
            Assert.AreEqual(DailyRewardDayState.Claimable, _instance.Items[0].State);
            Assert.AreEqual(0, _granter.GrantCount);

            _instance.ClaimButton.onClick.Invoke();

            Assert.AreEqual(1, _granter.GrantCount);
            Assert.IsFalse(_instance.ClaimButton.interactable);
            Assert.IsFalse(_instance.ClaimButton.gameObject.activeSelf);
            Assert.IsTrue(_instance.ComeBackTomorrowText.gameObject.activeSelf);
            Assert.IsTrue(_instance.gameObject.activeSelf);
            Assert.AreEqual(DailyRewardDayState.Claimed, _instance.Items[0].State);

            for (int i = 1; i < 7; i++)
                Assert.AreEqual(DailyRewardDayState.Locked, _instance.Items[i].State);

            _instance.ClaimButton.onClick.Invoke();
            Assert.AreEqual(1, _granter.GrantCount);
        }

        private DailyRewardController CreateController() => new(_config, _store, () => _nowUtc, _granter);

        private static DateTime LocalTimeOfDay(int dayOffset, int hour = 9)
        {
            DateTime baseLocal = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Local);
            return baseLocal.AddDays(dayOffset).AddHours(hour).ToUniversalTime();
        }
    }
}
