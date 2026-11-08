using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyReward.Tests
{
    public class DailyRewardButtonStateTests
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

            public event Action<Sprite> OnAvatarChange
            {
                add { }
                remove { }
            }

            public event Action<string> OnNameChange
            {
                add { }
                remove { }
            }

            public event Action OnProfileStyleChange
            {
                add { }
                remove { }
            }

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

            public T Show<T>() where T : PopupBase
            {
                ShowCallCount++;
                Visible = true;
                Showing = true;
                return null;
            }

            public void Hide<T>() where T : PopupBase
            {
                Visible = false;
                Showing = false;
            }

            public void Hide(PopupBase popup)
            {
                Visible = false;
                Showing = false;
            }

            public bool IsShowing<T>() where T : PopupBase => Showing;
            public bool IsVisible<T>() where T : PopupBase => Visible;
            public bool IsAnyVisible() => Visible;
            public T Get<T>() where T : PopupBase => null;
        }

        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();

            public T Load<T>(string moduleId) where T : class, new()
            {
                if (!_json.TryGetValue(moduleId, out string json))
                    return new T();

                return JsonUtility.FromJson<T>(json) ?? new T();
            }

            public void Save<T>(string moduleId, T data) where T : class => _json[moduleId] = JsonUtility.ToJson(data);
            public bool Has(string moduleId) => _json.ContainsKey(moduleId);
            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private sealed class NoopGranter : IRewardGranter
        {
            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false) { }
        }

        private FakeUserData _userData;
        private FakeGamePopup _popup;
        private MemorySaveStore _store;
        private NoopGranter _granter;
        private ModuleUiRegistry _uiRegistry;
        private DailyRewardConfig _config;
        private GameObject _root;

        [SetUp]
        public void SetUp()
        {
            _userData = new FakeUserData();
            _popup = new FakeGamePopup();
            _store = new MemorySaveStore();
            _granter = new NoopGranter();
            _uiRegistry = new ModuleUiRegistry();
            _config = ScriptableObject.CreateInstance<DailyRewardConfig>();
            _config.SetCycleConfig(7, 5);

            EjectService<IGameUserData>.Register(_userData);
            EjectService<IGamePopup>.Register(_popup);
            EjectService<IModuleSaveStore>.Register(_store);
            EjectService<IRewardGranter>.Register(_granter);
            EjectService<IModuleUiRegistry>.Register(_uiRegistry);
        }

        [TearDown]
        public void TearDown()
        {
            EjectService<IDailyRewardController>.Unregister();
            EjectService<IGameUserData>.Unregister();
            EjectService<IGamePopup>.Unregister();
            EjectService<IModuleSaveStore>.Unregister();
            EjectService<IRewardGranter>.Unregister();
            EjectService<IModuleUiRegistry>.Unregister();

            if (_root != null)
                UnityEngine.Object.DestroyImmediate(_root);

            if (_config != null)
                UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void LevelBelowStartAtLevel_ShowsLockedStateWithLevelText_AndClickDoesNotOpenPopup()
        {
            var controller = new DailyRewardController(_config, _store, () => DateTime.UtcNow, _granter);
            EjectService<IDailyRewardController>.Register(controller);
            _userData.Level = 3;

            DailyRewardButton button = CreateConfiguredButton();
            button.RefreshButtonState();

            Assert.IsTrue(button.LockedState.activeSelf);
            Assert.IsFalse(button.AvailableState.activeSelf);
            Assert.IsTrue(button.LevelUnlockText.gameObject.activeSelf);
            Assert.AreEqual("Lv.5", button.LevelUnlockText.text);

            button.OnButtonClick();
            Assert.AreEqual(0, _popup.ShowCallCount);
        }

        [Test]
        public void LevelAtOrAboveStartAtLevel_ShowsAvailableState_AndClickOpensSinglePopupInstance()
        {
            var controller = new DailyRewardController(_config, _store, () => DateTime.UtcNow, _granter);
            EjectService<IDailyRewardController>.Register(controller);
            _userData.Level = 5;

            DailyRewardButton button = CreateConfiguredButton();
            button.RefreshButtonState();

            Assert.IsTrue(button.AvailableState.activeSelf);
            Assert.IsFalse(button.LockedState.activeSelf);
            Assert.IsFalse(button.LevelUnlockText.gameObject.activeSelf);

            button.OnButtonClick();
            Assert.AreEqual(1, _popup.ShowCallCount);

            button.OnButtonClick();
            Assert.AreEqual(1, _popup.ShowCallCount);

            _popup.Hide<DailyRewardPopup>();
            _userData.Level = 9;
            button.Refresh();
            button.OnButtonClick();
            Assert.AreEqual(2, _popup.ShowCallCount);
        }

        [Test]
        public void ControllerAndModuleInstall_ReadsConfigAsset_BindsController_AndMountsHomeButton()
        {
            var assetConfig = Resources.Load<DailyRewardConfig>(DailyRewardModule.ConfigResourcePath);
            Assert.IsNotNull(assetConfig);

            var customController = new DailyRewardController(_config, _store, () => DateTime.UtcNow, _granter);
            Assert.AreEqual(7, customController.GetCycleDays());
            Assert.AreEqual(5, customController.GetStartAtLevel());

            var module = new DailyRewardModule(_config);
            module.Install();

            IDailyRewardController bound = EjectService<IDailyRewardController>.Value;
            Assert.IsNotNull(bound);
            Assert.AreEqual(7, bound.GetCycleDays());
            Assert.AreEqual(5, bound.GetStartAtLevel());

            var prefab = Resources.Load<GameObject>(DailyRewardModule.HomeButtonResourcePath);
            Assert.IsNotNull(prefab);

            _userData.Level = 2;
            _root = UnityEngine.Object.Instantiate(prefab);
            var mountedButton = _root.GetComponent<DailyRewardButton>();
            Assert.IsNotNull(mountedButton);
            mountedButton.Refresh();
            Assert.IsTrue(mountedButton.LockedState.activeSelf);
            Assert.IsFalse(mountedButton.AvailableState.activeSelf);
            Assert.AreEqual("Lv.5", mountedButton.LevelUnlockText.text);

            _userData.Level = 5;
            mountedButton.Refresh();
            Assert.IsTrue(mountedButton.AvailableState.activeSelf);
            Assert.IsFalse(mountedButton.LockedState.activeSelf);

            module.Uninstall();
            Assert.IsNull(EjectService<IDailyRewardController>.Value);
        }

        private DailyRewardButton CreateConfiguredButton()
        {
            _root = new GameObject("DailyRewardButton", typeof(RectTransform), typeof(Button), typeof(DailyRewardButton));
            var available = new GameObject("AvailableState", typeof(RectTransform));
            available.transform.SetParent(_root.transform, false);
            var locked = new GameObject("LockedState", typeof(RectTransform));
            locked.transform.SetParent(_root.transform, false);
            var textGo = new GameObject("LevelUnlockText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(locked.transform, false);

            var btn = _root.GetComponent<DailyRewardButton>();
            btn.Configure(available, locked, textGo.GetComponent<TMP_Text>(), _root.GetComponent<Button>());
            return btn;
        }
    }
}
