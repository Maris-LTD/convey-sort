using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.DailyReward.Tests
{
    public class DailyRewardDoubleClaimTests
    {
        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> _json = new();
            public T Load<T>(string moduleId) where T : class, new() =>
                _json.TryGetValue(moduleId, out string json) ? JsonUtility.FromJson<T>(json) ?? new T() : new T();
            public void Save<T>(string moduleId, T data) where T : class => _json[moduleId] = JsonUtility.ToJson(data);
            public bool Has(string moduleId) => _json.ContainsKey(moduleId);
            public void Clear(string moduleId) => _json.Remove(moduleId);
        }

        private sealed class FakeRewardGranter : IRewardGranter
        {
            public readonly List<List<RewardData>> Grants = new();
            public readonly List<string> Sources = new();
            public int Coins { get; private set; }
            public int BoosterCount { get; private set; }

            public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
            {
                var batch = new List<RewardData>(rewards);
                Grants.Add(batch);
                Sources.Add(source);
                for (int i = 0; i < batch.Count; i++)
                {
                    if (batch[i].itemType == ItemType.Coin) Coins += batch[i].amount;
                    else if (batch[i].itemType == ItemType.Booster3 || batch[i].itemType == ItemType.Booster4) BoosterCount += batch[i].amount;
                }
            }
        }

        private sealed class FakeGameAds : IGameAds
        {
            public bool CanShow { get; set; } = true;
            public bool ShouldComplete { get; set; } = true;
            public readonly List<string> OfferedPlacements = new();
            public readonly List<string> ShownRewardPlacements = new();

            public bool CanShowReward(string placement) => CanShow;
            public void NotifyRewardOffered(string placement) => OfferedPlacements.Add(placement);
            public bool TryShowReward(string placement, Action onComplete, Action onFail)
            {
                ShownRewardPlacements.Add(placement);
                if (!CanShow) { onFail?.Invoke(); return false; }
                if (ShouldComplete) { onComplete?.Invoke(); return true; }
                onFail?.Invoke();
                return false;
            }
            public bool TryShowInter(string placement, Action onComplete, Action onFail) => false;
        }

        private MemorySaveStore _store;
        private FakeRewardGranter _granter;
        private FakeGameAds _ads;
        private DailyRewardConfig _config;
        private DailyRewardPopup _popupInstance;
        private DateTime _nowUtc;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _granter = new FakeRewardGranter();
            _ads = new FakeGameAds();
            _config = ScriptableObject.CreateInstance<DailyRewardConfig>();
            _config.SetRewards(new[]
            {
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 100 },
                new DailyRewardEntry { itemType = ItemType.Booster3, amount = 2 },
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 200 },
                new DailyRewardEntry { itemType = ItemType.Booster4, amount = 1 },
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 300 },
                new DailyRewardEntry { itemType = ItemType.Booster3, amount = 2 },
                new DailyRewardEntry { itemType = ItemType.Coin, amount = 500 }
            });
            _nowUtc = LocalTimeOfDay(0);
        }

        [TearDown]
        public void TearDown()
        {
            EjectService<IDailyRewardController>.Unregister();
            EjectService<IGameAds>.Unregister();
            if (_popupInstance != null) UnityEngine.Object.DestroyImmediate(_popupInstance.gameObject);
            if (_config != null) UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void Controller_TryClaimDouble_GrantsTwiceTheReward_AndAdvancesClaimedDayOnce()
        {
            var controller = CreateController();
            Assert.IsTrue(controller.CanClaimToday());
            Assert.IsTrue(controller.TryClaimDouble());
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(200, _granter.Coins);
            Assert.AreEqual(DailyRewardIds.Source, _granter.Sources[0]);
            Assert.AreEqual(1, LoadSave().claimedDays);
            Assert.IsFalse(controller.CanClaimToday());
            Assert.AreEqual(DailyRewardDayState.Claimed, controller.GetDayState(0));
            Assert.AreEqual(DailyRewardDayState.Locked, controller.GetDayState(1));
        }

        [Test]
        public void Controller_TryClaimDouble_OnBoosterDay_DoublesBoosterQuantity()
        {
            var controller = CreateController();
            Assert.IsTrue(controller.TryClaim());
            _nowUtc = LocalTimeOfDay(1);
            Assert.IsTrue(controller.CanClaimToday());
            Assert.AreEqual(DailyRewardDayState.Claimable, controller.GetDayState(1));
            Assert.IsTrue(controller.TryClaimDouble());
            Assert.AreEqual(4, _granter.BoosterCount);
            Assert.AreEqual(2, LoadSave().claimedDays);
            Assert.IsFalse(controller.CanClaimToday());
        }

        [Test]
        public void Controller_TryClaimDouble_WhenAlreadyClaimedToday_ReturnsFalse_DoesNotGrantTwice()
        {
            var controller = CreateController();
            Assert.IsTrue(controller.TryClaim());
            Assert.AreEqual(100, _granter.Coins);
            Assert.IsFalse(controller.TryClaimDouble());
            Assert.AreEqual(100, _granter.Coins);
            Assert.AreEqual(1, _granter.Grants.Count);
            Assert.AreEqual(1, LoadSave().claimedDays);
        }

        [Test]
        public void Controller_TryClaimWithMultiplier_GrantsMultiplierAmount()
        {
            var controller = CreateController();
            Assert.IsTrue(controller.TryClaim(3));
            Assert.AreEqual(300, _granter.Coins);
            Assert.AreEqual(1, LoadSave().claimedDays);
        }

        [Test]
        public void Popup_WhenClaimable_ClaimDoubleButtonIsActive_Interactable_AndNotifiesRewardOffered()
        {
            var controller = CreateController();
            var popup = InstantiatePopup(controller);
            Assert.IsTrue(popup.ClaimButton.interactable);
            Assert.IsNotNull(popup.ClaimDoubleButton);
            Assert.IsTrue(popup.ClaimDoubleButton.gameObject.activeSelf);
            Assert.IsTrue(popup.ClaimDoubleButton.interactable);
            CollectionAssert.Contains(_ads.OfferedPlacements, DailyRewardIds.DailyRewardDouble);
        }

        [Test]
        public void Popup_ClaimDoubleButton_WhenAdCompletes_GrantsDouble_DisablesButtons_AndUpdatesStateToClaimed()
        {
            var controller = CreateController();
            var popup = InstantiatePopup(controller);
            _ads.ShouldComplete = true;
            popup.ClaimDoubleButton.onClick.Invoke();
            CollectionAssert.Contains(_ads.ShownRewardPlacements, DailyRewardIds.DailyRewardDouble);
            Assert.AreEqual(200, _granter.Coins);
            Assert.IsFalse(popup.ClaimButton.interactable);
            Assert.IsFalse(popup.ClaimDoubleButton.interactable);
            Assert.AreEqual(DailyRewardDayState.Claimed, popup.Items[0].State);
            Assert.AreEqual(DailyRewardDayState.Locked, popup.Items[1].State);
        }

        [Test]
        public void Popup_ClaimDoubleButton_WhenAdFailsOrClosesEarly_DoesNotGrant_KeepsClaimable()
        {
            var controller = CreateController();
            var popup = InstantiatePopup(controller);
            _ads.ShouldComplete = false;
            popup.ClaimDoubleButton.onClick.Invoke();
            CollectionAssert.Contains(_ads.ShownRewardPlacements, DailyRewardIds.DailyRewardDouble);
            Assert.AreEqual(0, _granter.Coins);
            Assert.AreEqual(0, _granter.Grants.Count);
            Assert.IsTrue(controller.CanClaimToday());
            Assert.IsTrue(popup.ClaimButton.interactable);
            Assert.IsTrue(popup.ClaimDoubleButton.interactable);
            Assert.AreEqual(DailyRewardDayState.Claimable, popup.Items[0].State);

            popup.ClaimButton.onClick.Invoke();
            Assert.AreEqual(100, _granter.Coins);
            Assert.IsFalse(popup.ClaimButton.interactable);
            Assert.IsFalse(popup.ClaimDoubleButton.interactable);
        }

        [Test]
        public void Popup_WhenAlreadyClaimedToday_BothClaimButtonsDisabled()
        {
            var controller = CreateController();
            Assert.IsTrue(controller.TryClaim());
            var popup = InstantiatePopup(controller);
            Assert.IsFalse(popup.ClaimButton.interactable);
            Assert.IsFalse(popup.ClaimButton.gameObject.activeSelf);
            Assert.IsFalse(popup.ClaimDoubleButton.interactable);
            Assert.IsTrue(popup.ComeBackTomorrowText.gameObject.activeSelf);
            Assert.AreEqual(DailyRewardDayState.Claimed, popup.Items[0].State);
        }

        [Test]
        public void Popup_WhenCannotShowReward_ClaimDoubleButtonIsDisabled_AndClickDoesNotTriggerAd()
        {
            _ads.CanShow = false;
            var controller = CreateController();
            var popup = InstantiatePopup(controller);
            Assert.IsTrue(popup.ClaimButton.interactable);
            Assert.IsFalse(popup.ClaimDoubleButton.interactable);
            popup.ClaimDoubleButton.onClick.Invoke();
            Assert.AreEqual(0, _ads.ShownRewardPlacements.Count);
            Assert.AreEqual(0, _granter.Grants.Count);
        }

        private DailyRewardController CreateController() => new(_config, _store, () => _nowUtc, _granter);

        private DailyRewardPopup InstantiatePopup(IDailyRewardController controller)
        {
            EjectService<IDailyRewardController>.Register(controller);
            EjectService<IGameAds>.Register(_ads);
            var prefab = Resources.Load<DailyRewardPopup>("DailyReward/DailyRewardPopup");
            _popupInstance = UnityEngine.Object.Instantiate(prefab);
            _popupInstance.gameObject.SetActive(true);
            _popupInstance.SetController(controller);
            _popupInstance.SetGameAds(_ads);
            _popupInstance.Init();
            return _popupInstance;
        }

        private DailyRewardSaveData LoadSave() => _store.Load<DailyRewardSaveData>(DailyRewardIds.ModuleId);

        private static DateTime LocalTimeOfDay(int dayOffset, int hour = 9)
        {
            DateTime baseLocal = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Local);
            return baseLocal.AddDays(dayOffset).AddHours(hour).ToUniversalTime();
        }
    }
}