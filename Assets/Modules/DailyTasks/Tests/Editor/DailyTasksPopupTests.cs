using System;
using System.Collections.Generic;
using System.Reflection;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyTasks.Tests
{
    public class DailyTasksPopupTests
    {
        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();
            public T Load<T>(string moduleId) where T : class, new() =>
                _json.TryGetValue(moduleId, out string s) ? JsonUtility.FromJson<T>(s) ?? new T() : new T();
            public void Save<T>(string moduleId, T data) where T : class =>
                _json[moduleId] = JsonUtility.ToJson(data);
            public bool Has(string moduleId) => _json.ContainsKey(moduleId);
            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private sealed class FakeRewardGranter : IRewardGranter
        {
            public int GrantCount { get; private set; }
            public int TotalCoins { get; private set; }
            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                GrantCount++;
                if (rewards == null)
                    return;
                foreach (var r in rewards)
                {
                    if (r.itemType == ItemType.Coin)
                        TotalCoins += r.amount;
                }
            }
        }

        private MemorySaveStore _store;
        private FakeRewardGranter _granter;
        private DailyTasksConfig _config;
        private DailyTasksPopup _instance;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _granter = new FakeRewardGranter();
            _config = Resources.Load<DailyTasksConfig>("DailyTasks/DailyTasksConfig");
        }

        [TearDown]
        public void TearDown()
        {
            EjectService<IDailyTasksController>.Unregister();
            if (_instance != null)
                UnityEngine.Object.DestroyImmediate(_instance.gameObject);
        }

        [Test]
        public void PopupPathAttribute_MatchesResourcesPrefab_AndPrefabHasValidWiring()
        {
            var attr = typeof(DailyTasksPopup).GetCustomAttribute<PopupPathAttribute>();
            Assert.IsNotNull(attr);
            Assert.AreEqual("DailyTasks/DailyTasksPopup", attr.Path);

            var prefab = Resources.Load<DailyTasksPopup>(attr.Path);
            Assert.IsNotNull(prefab);
            Assert.IsNotNull(prefab.CloseButton);
            Assert.IsNotNull(prefab.ActivityPointsText);
            Assert.IsNotNull(prefab.ActivitySlider);
            Assert.AreEqual(4, prefab.ChestMilestones.Count);
            Assert.AreEqual(5, prefab.TaskItems.Count);

            for (int i = 0; i < prefab.ChestMilestones.Count; i++)
                Assert.IsNotNull(prefab.ChestMilestones[i]);

            for (int i = 0; i < prefab.TaskItems.Count; i++)
                Assert.IsNotNull(prefab.TaskItems[i]);

            var configAsset = Resources.Load<DailyTasksConfig>("DailyTasks/DailyTasksConfig");
            Assert.IsNotNull(configAsset);
            Assert.AreEqual(5, configAsset.Tasks.Count);
            Assert.AreEqual(4, configAsset.ChestMilestones.Count);
        }

        [Test]
        public void Refresh_DisplaysTasksAndMilestones_WithCorrectInitialStates()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter);
            var prefab = Resources.Load<DailyTasksPopup>("DailyTasks/DailyTasksPopup");
            _instance = UnityEngine.Object.Instantiate(prefab);
            _instance.SetController(controller);
            _instance.Init();

            Assert.AreEqual("0/80", _instance.ActivityPointsText.text);
            Assert.AreEqual(0, _instance.ActivitySlider.value);

            for (int i = 0; i < 4; i++)
            {
                var chest = _instance.ChestMilestones[i];
                Assert.IsTrue(chest.gameObject.activeSelf);
                Assert.AreEqual(DailyChestState.Locked, chest.State);
                Assert.IsFalse(chest.ChestButton.interactable);
            }

            for (int i = 0; i < 5; i++)
            {
                var item = _instance.TaskItems[i];
                Assert.IsTrue(item.gameObject.activeSelf);
                Assert.AreEqual(DailyTaskState.InProgress, item.State);
                Assert.IsFalse(item.ClaimButton.interactable);
            }
        }

        [Test]
        public void ClaimTask_WhenClaimable_InvokesTryClaimTask_AndUpdatesViewAndPoints()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter);
            var prefab = Resources.Load<DailyTasksPopup>("DailyTasks/DailyTasksPopup");
            _instance = UnityEngine.Object.Instantiate(prefab);
            _instance.SetController(controller);
            _instance.Init();

            controller.AddProgress(DailyTaskType.SortBalls, 20);
            _instance.Refresh();

            var task0 = _instance.TaskItems[0];
            Assert.AreEqual(DailyTaskState.Claimable, task0.State);
            Assert.IsTrue(task0.ClaimButton.interactable);
            Assert.AreEqual(0, _granter.GrantCount);

            task0.ClaimButton.onClick.Invoke();

            Assert.AreEqual(1, _granter.GrantCount);
            Assert.AreEqual(DailyTaskState.Claimed, task0.State);
            Assert.IsFalse(task0.ClaimButton.interactable);
            Assert.AreEqual("10/80", _instance.ActivityPointsText.text);
            Assert.AreEqual(10, _instance.ActivitySlider.value);

            task0.ClaimButton.onClick.Invoke();
            Assert.AreEqual(1, _granter.GrantCount);
        }

        [Test]
        public void ClaimChest_WhenClaimable_InvokesTryClaimChest_AndUpdatesMilestoneView()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter);
            var prefab = Resources.Load<DailyTasksPopup>("DailyTasks/DailyTasksPopup");
            _instance = UnityEngine.Object.Instantiate(prefab);
            _instance.SetController(controller);
            _instance.Init();

            controller.AddProgress(DailyTaskType.SortBalls, 20);
            controller.AddProgress(DailyTaskType.WinLevels, 1);
            _instance.Refresh();

            _instance.TaskItems[0].ClaimButton.onClick.Invoke();
            _instance.TaskItems[1].ClaimButton.onClick.Invoke();

            Assert.AreEqual(25, controller.GetCurrentActivityPoints());
            Assert.AreEqual("25/80", _instance.ActivityPointsText.text);

            var chest0 = _instance.ChestMilestones[0];
            Assert.AreEqual(DailyChestState.Claimable, chest0.State);
            Assert.IsTrue(chest0.ChestButton.interactable);

            int prevGrants = _granter.GrantCount;
            chest0.ChestButton.onClick.Invoke();

            Assert.AreEqual(prevGrants + 1, _granter.GrantCount);
            Assert.AreEqual(DailyChestState.Claimed, chest0.State);
            Assert.IsFalse(chest0.ChestButton.interactable);

            chest0.ChestButton.onClick.Invoke();
            Assert.AreEqual(prevGrants + 1, _granter.GrantCount);
        }

        [Test]
        public void DependencyInjection_WorksWithEjectService()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter);
            EjectService<IDailyTasksController>.Register(controller);

            var prefab = Resources.Load<DailyTasksPopup>("DailyTasks/DailyTasksPopup");
            _instance = UnityEngine.Object.Instantiate(prefab);
            _instance.Init();

            Assert.AreEqual("0/80", _instance.ActivityPointsText.text);
            Assert.AreEqual(5, _instance.TaskItems.Count);
        }
    }
}
