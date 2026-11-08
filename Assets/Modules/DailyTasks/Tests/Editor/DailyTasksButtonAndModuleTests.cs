using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Events;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyTasks.Tests
{
    public class DailyTasksButtonAndModuleTests
    {
        private sealed class FakeUserData : IGameUserData
        {
            public string UserName => "Tester";
            public int Level { get; set; }
            public int AvatarId => 0;
            public string WinRate => "100%";
            public int FirstTryWinRate => 100;
            public int HighestWinStreak => 1;
            public int WinStreakCount => 1;
            public bool HasGoldenProfile => false;
            public event Action<Sprite> OnAvatarChange { add { } remove { } }
            public event Action<string> OnNameChange { add { } remove { } }
            public event Action OnProfileStyleChange { add { } remove { } }
            public void LevelResult(bool isWin, bool firstTryWin) { }
            public bool IsAvatarUnlocked(int avatarId) => true;
            public void ChangeProfile(int avatarId, Sprite avatar, string userName) { }
            public void SetGoldenProfile(DateTime endTime) { }
        }

        private sealed class FakeGamePopup : IGamePopup
        {
            public int ShowCallCount { get; private set; }
            public bool Visible { get; set; }
            public bool Showing { get; set; }
            public T Show<T>() where T : PopupBase { ShowCallCount++; Visible = true; Showing = true; return null; }
            public void Hide<T>() where T : PopupBase { Visible = false; Showing = false; }
            public void Hide(PopupBase popup) { Visible = false; Showing = false; }
            public bool IsShowing<T>() where T : PopupBase => Showing;
            public bool IsVisible<T>() where T : PopupBase => Visible;
            public bool IsAnyVisible() => Visible;
            public T Get<T>() where T : PopupBase => null;
        }

        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();
            public T Load<T>(string moduleId) where T : class, new() =>
                _json.TryGetValue(moduleId, out string json) ? JsonUtility.FromJson<T>(json) ?? new T() : new T();
            public void Save<T>(string moduleId, T data) where T : class => _json[moduleId] = JsonUtility.ToJson(data);
            public bool Has(string moduleId) => _json.ContainsKey(moduleId);
            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private sealed class NoopGranter : IRewardGranter
        {
            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false) { }
        }

        private sealed class TestEventBus : IEventBus
        {
            private readonly Dictionary<Type, Delegate> _handlers = new();
            public void Publish<T>(T evt) where T : struct { if (_handlers.TryGetValue(typeof(T), out Delegate d)) ((Action<T>)d)?.Invoke(evt); }
            public void Subscribe<T>(Action<T> handler) where T : struct { var t = typeof(T); _handlers[t] = _handlers.TryGetValue(t, out Delegate d) ? Delegate.Combine(d, handler) : handler; }
            public void Unsubscribe<T>(Action<T> handler) where T : struct { var t = typeof(T); if (_handlers.TryGetValue(t, out Delegate d)) { var r = Delegate.Remove(d, handler); if (r == null) _handlers.Remove(t); else _handlers[t] = r; } }
            public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct { Subscribe(listener); return new Sub(() => Unsubscribe(listener)); }
            public void Clear() => _handlers.Clear();
            private sealed class Sub : IDisposable { private Action _a; public Sub(Action a) => _a = a; public void Dispose() { _a?.Invoke(); _a = null; } }
        }

        private FakeUserData _userData;
        private FakeGamePopup _popup;
        private MemorySaveStore _store;
        private NoopGranter _granter;
        private ModuleUiRegistry _uiRegistry;
        private TestEventBus _eventBus;
        private DailyTasksConfig _config;
        private GameObject _root;

        [SetUp]
        public void SetUp()
        {
            _userData = new FakeUserData();
            _popup = new FakeGamePopup();
            _store = new MemorySaveStore();
            _granter = new NoopGranter();
            _uiRegistry = new ModuleUiRegistry();
            _eventBus = new TestEventBus();

            _config = ScriptableObject.CreateInstance<DailyTasksConfig>();
            _config.SetStartAtLevel(4);
            _config.SetTasks(new List<DailyTaskConfigEntry>
            {
                new() { taskId = "task_win", taskType = DailyTaskType.WinLevels, targetProgress = 1, activityPoints = 20 }
            });
            _config.SetChestMilestones(new List<DailyChestMilestone>
            {
                new() { milestoneId = "chest_1", requiredPoints = 20 }
            });

            EjectService<IGameUserData>.Register(_userData);
            EjectService<IGamePopup>.Register(_popup);
            EjectService<IModuleSaveStore>.Register(_store);
            EjectService<IRewardGranter>.Register(_granter);
            EjectService<IModuleUiRegistry>.Register(_uiRegistry);
            EjectService<IEventBus>.Register(_eventBus);
        }

        [TearDown]
        public void TearDown()
        {
            EjectService<IDailyTasksController>.Unregister();
            EjectService<IGameUserData>.Unregister();
            EjectService<IGamePopup>.Unregister();
            EjectService<IModuleSaveStore>.Unregister();
            EjectService<IRewardGranter>.Unregister();
            EjectService<IModuleUiRegistry>.Unregister();
            EjectService<IEventBus>.Unregister();

            if (_root != null)
                UnityEngine.Object.DestroyImmediate(_root);

            if (_config != null)
                UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void LevelBelowStartAtLevel_ShowsLockedState_AndClickDoesNotOpenPopup()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter, _eventBus);
            EjectService<IDailyTasksController>.Register(controller);
            _userData.Level = 2;

            DailyTasksButton button = CreateConfiguredButton();
            button.RefreshButtonState();

            Assert.IsTrue(button.LockedState.activeSelf);
            Assert.IsFalse(button.AvailableState.activeSelf);
            Assert.IsTrue(button.LevelUnlockText.gameObject.activeSelf);
            Assert.AreEqual("Lv.4", button.LevelUnlockText.text);
            Assert.IsFalse(button.NotificationBadge.activeSelf);

            button.OnButtonClick();
            Assert.AreEqual(0, _popup.ShowCallCount);
        }

        [Test]
        public void LevelAtOrAboveStartAtLevel_ShowsAvailableState_AndClickOpensSinglePopupInstance()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter, _eventBus);
            EjectService<IDailyTasksController>.Register(controller);
            _userData.Level = 4;

            DailyTasksButton button = CreateConfiguredButton();
            button.RefreshButtonState();

            Assert.IsTrue(button.AvailableState.activeSelf);
            Assert.IsFalse(button.LockedState.activeSelf);
            Assert.IsFalse(button.LevelUnlockText.gameObject.activeSelf);

            button.OnButtonClick();
            Assert.AreEqual(1, _popup.ShowCallCount);

            button.OnButtonClick();
            Assert.AreEqual(1, _popup.ShowCallCount);

            _popup.Hide<DailyTasksPopup>();
            button.Refresh();
            button.OnButtonClick();
            Assert.AreEqual(2, _popup.ShowCallCount);
        }

        [Test]
        public void NotificationBadge_ReflectsClaimableTaskAndChest()
        {
            var controller = new DailyTasksController(_config, _store, () => DateTime.UtcNow, _granter, _eventBus);
            EjectService<IDailyTasksController>.Register(controller);
            _userData.Level = 5;

            DailyTasksButton button = CreateConfiguredButton();
            button.Refresh();
            Assert.IsFalse(button.NotificationBadge.activeSelf);

            controller.AddProgress(DailyTaskType.WinLevels, 1);
            button.Refresh();
            Assert.IsTrue(button.NotificationBadge.activeSelf);

            controller.TryClaimTask("task_win");
            button.Refresh();
            Assert.IsTrue(button.NotificationBadge.activeSelf);

            controller.TryClaimChest("chest_1");
            button.Refresh();
            Assert.IsFalse(button.NotificationBadge.activeSelf);
        }

        [Test]
        public void DailyTasksModule_InstallAndUninstall_Lifecycle()
        {
            var module = new DailyTasksModule(_config);
            Assert.AreEqual(DailyTasksIds.ModuleId, module.ModuleId);

            module.Install();
            IDailyTasksController bound = EjectService<IDailyTasksController>.Value;
            Assert.IsNotNull(bound);
            Assert.AreEqual(4, bound.GetStartAtLevel());

            var prefab = Resources.Load<GameObject>(DailyTasksModule.HomeButtonResourcePath);
            Assert.IsNotNull(prefab);

            _root = UnityEngine.Object.Instantiate(prefab);
            var mountedButton = _root.GetComponent<DailyTasksButton>();
            Assert.IsNotNull(mountedButton);

            _userData.Level = 1;
            mountedButton.Refresh();
            Assert.IsTrue(mountedButton.LockedState.activeSelf);

            module.Uninstall();
            Assert.IsNull(EjectService<IDailyTasksController>.Value);
        }

        private DailyTasksButton CreateConfiguredButton()
        {
            _root = new GameObject("DailyTasksButton", typeof(RectTransform), typeof(Button), typeof(DailyTasksButton));
            var available = new GameObject("AvailableState", typeof(RectTransform));
            available.transform.SetParent(_root.transform, false);
            var locked = new GameObject("LockedState", typeof(RectTransform));
            locked.transform.SetParent(_root.transform, false);
            var textGo = new GameObject("LevelUnlockText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(locked.transform, false);
            var badgeGo = new GameObject("NotificationBadge", typeof(RectTransform));
            badgeGo.transform.SetParent(_root.transform, false);

            var btn = _root.GetComponent<DailyTasksButton>();
            btn.Configure(available, locked, textGo.GetComponent<TMP_Text>(), badgeGo, _root.GetComponent<Button>());
            return btn;
        }
    }
}
