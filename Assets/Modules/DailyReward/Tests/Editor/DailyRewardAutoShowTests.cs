using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyReward.Tests
{
    public class DailyRewardAutoShowTests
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
            public int ShowDailyRewardCount { get; private set; }
            public bool DailyRewardVisible { get; set; }
            public bool DailyRewardShowing { get; set; }
            public bool OtherPopupVisible { get; set; }

            public T Show<T>() where T : PopupBase
            {
                if (typeof(T) == typeof(DailyRewardPopup))
                {
                    ShowDailyRewardCount++;
                    DailyRewardVisible = true;
                    DailyRewardShowing = true;
                }
                else
                {
                    OtherPopupVisible = true;
                }
                return null;
            }

            public void Hide<T>() where T : PopupBase
            {
                if (typeof(T) == typeof(DailyRewardPopup))
                {
                    DailyRewardVisible = false;
                    DailyRewardShowing = false;
                }
                else
                {
                    OtherPopupVisible = false;
                }
            }

            public void Hide(PopupBase popup) => DailyRewardVisible = DailyRewardShowing = OtherPopupVisible = false;
            public bool IsShowing<T>() where T : PopupBase => typeof(T) == typeof(DailyRewardPopup) && DailyRewardShowing;
            public bool IsVisible<T>() where T : PopupBase => typeof(T) == typeof(DailyRewardPopup) && DailyRewardVisible;
            public bool IsAnyVisible() => DailyRewardVisible || OtherPopupVisible;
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

        private FakeUserData _userData;
        private FakeGamePopup _popup;
        private MemorySaveStore _store;
        private NoopGranter _granter;
        private DailyRewardConfig _config;
        private DateTime _nowUtc;
        private GameObject _root;

        [SetUp]
        public void SetUp()
        {
            _userData = new FakeUserData { Level = 5 };
            _popup = new FakeGamePopup();
            _store = new MemorySaveStore();
            _granter = new NoopGranter();
            _config = ScriptableObject.CreateInstance<DailyRewardConfig>();
            _config.SetCycleConfig(7, 5);
            var entries = new List<DailyRewardEntry>();
            for (int i = 0; i < 7; i++)
                entries.Add(new DailyRewardEntry { itemType = ItemType.Coin, amount = (i + 1) * 50 });
            _config.SetRewards(entries);
            _nowUtc = LocalTimeOfDay(0, 9);

            EjectService<IGameUserData>.Register(_userData);
            EjectService<IGamePopup>.Register(_popup);
            EjectService<IModuleSaveStore>.Register(_store);
            EjectService<IRewardGranter>.Register(_granter);
        }

        [TearDown]
        public void TearDown()
        {
            EjectService<IDailyRewardController>.Unregister();
            EjectService<IGameUserData>.Unregister();
            EjectService<IGamePopup>.Unregister();
            EjectService<IModuleSaveStore>.Unregister();
            EjectService<IRewardGranter>.Unregister();

            if (_root != null)
                UnityEngine.Object.DestroyImmediate(_root);
            if (_config != null)
                UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void FirstHomeEntryInLocalDay_ShowsOnce_SecondEntrySameDayDoesNotShow_NextDayShowsAgain()
        {
            var controller = CreateAndRegisterController();
            DailyRewardStep step = CreateStep();

            Assert.IsFalse(step.Run().MoveNext());
            Assert.AreEqual(1, _popup.ShowDailyRewardCount);
            Assert.IsTrue(controller.HasAutoShownToday());
            Assert.AreEqual(_nowUtc.Ticks, _store.Load<DailyRewardSaveData>(DailyRewardIds.ModuleId).lastAutoShowUtcTicks);

            _popup.Hide<DailyRewardPopup>();
            _nowUtc = LocalTimeOfDay(0, 18);

            Assert.IsTrue(controller.CanClaimToday());
            Assert.IsFalse(step.Run().MoveNext());
            Assert.AreEqual(1, _popup.ShowDailyRewardCount);

            _nowUtc = LocalTimeOfDay(1, 8);
            Assert.IsFalse(controller.HasAutoShownToday());

            Assert.IsFalse(step.Run().MoveNext());
            Assert.AreEqual(2, _popup.ShowDailyRewardCount);
            Assert.IsTrue(controller.HasAutoShownToday());
        }

        [Test]
        public void AlreadyClaimedToday_OrLevelBelowStartAtLevel_DoesNotAutoShowPopup()
        {
            var controller = CreateAndRegisterController();
            DailyRewardStep step = CreateStep();

            _userData.Level = 4;
            Assert.IsFalse(step.Run().MoveNext());
            Assert.AreEqual(0, _popup.ShowDailyRewardCount);
            Assert.IsFalse(controller.HasAutoShownToday());

            _userData.Level = 5;
            Assert.IsTrue(controller.TryClaim());
            Assert.IsFalse(controller.CanClaimToday());

            Assert.IsFalse(step.Run().MoveNext());
            Assert.AreEqual(0, _popup.ShowDailyRewardCount);
        }

        [Test]
        public void WhenOtherPopupVisible_DoesNotShowOrMarkShown_AndManualButtonStillOpensPopup()
        {
            var controller = CreateAndRegisterController();
            DailyRewardStep step = CreateStep();
            _popup.OtherPopupVisible = true;

            Assert.IsFalse(step.Run().MoveNext());
            Assert.AreEqual(0, _popup.ShowDailyRewardCount);
            Assert.IsFalse(controller.HasAutoShownToday());

            _popup.OtherPopupVisible = false;
            var btnGo = new GameObject("Btn", typeof(RectTransform), typeof(Button), typeof(DailyRewardButton));
            btnGo.transform.SetParent(_root.transform, false);
            btnGo.GetComponent<DailyRewardButton>().OnButtonClick();

            Assert.AreEqual(1, _popup.ShowDailyRewardCount);
        }

        [Test]
        public void HomePagePrefab_PlacesDailyRewardStepInEntrySteps_AfterReleaseInputStep()
        {
            var homePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/OutGame/HomePage.prefab");
            Assert.IsNotNull(homePrefab);

            var dailyStep = homePrefab.GetComponentInChildren<DailyRewardStep>(true);
            Assert.IsNotNull(dailyStep);

            Component homePage = homePrefab.GetComponent("HomePage");
            Assert.IsNotNull(homePage);

            FieldInfo field = homePage.GetType().GetField("entrySteps", BindingFlags.Instance | BindingFlags.NonPublic);
            var steps = field?.GetValue(homePage) as IList;
            Assert.IsNotNull(steps);

            int releaseIndex = -1;
            int dailyIndex = -1;
            for (int i = 0; i < steps.Count; i++)
            {
                if (steps[i] == null) continue;
                if (steps[i].GetType().Name == "ReleaseInputStep") releaseIndex = i;
                if (ReferenceEquals(steps[i], dailyStep)) dailyIndex = i;
            }

            Assert.GreaterOrEqual(releaseIndex, 0);
            Assert.Greater(dailyIndex, releaseIndex);
        }

        private DailyRewardController CreateAndRegisterController()
        {
            var controller = new DailyRewardController(_config, _store, () => _nowUtc, _granter);
            EjectService<IDailyRewardController>.Register(controller);
            return controller;
        }

        private DailyRewardStep CreateStep()
        {
            _root = new GameObject("StepRoot", typeof(RectTransform), typeof(DailyRewardStep));
            return _root.GetComponent<DailyRewardStep>();
        }

        private static DateTime LocalTimeOfDay(int dayOffset, int hour) =>
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Local).AddDays(dayOffset).AddHours(hour).ToUniversalTime();
    }
}
