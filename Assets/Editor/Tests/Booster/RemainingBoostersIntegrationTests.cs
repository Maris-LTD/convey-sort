using System;
using System.Collections.Generic;
using System.Reflection;
using BallSort.Adapter;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MNV;

namespace BallSort.Tests.Editor.Booster
{
    [TestFixture]
    public class RemainingBoostersIntegrationTests
    {
        private readonly List<GameObject> _createdObjects = new();

        [TearDown]
        public void TearDown()
        {
            for (int i = _createdObjects.Count - 1; i >= 0; i--)
            {
                if (_createdObjects[i] != null)
                    UnityEngine.Object.DestroyImmediate(_createdObjects[i]);
            }
            _createdObjects.Clear();
        }

        [TestCase(BoosterType.AddSlot)]
        [TestCase(BoosterType.RemoveColor)]
        public void ZeroQuantity_ClickOpensBuyPopup_BuyWithCoinDeductsExactCostAndAllowsImmediateUse(BoosterType type)
        {
            var harness = CreateIntegrationHarness(currentLevel: 20, initialCoins: 1000);
            var buttonView = harness.ButtonViews[type];
            int expectedCost = GameConfigAdapter.BoosterPerPurchase * BoosterPriceConfig.GetCoinPrice(type);

            Assert.Greater(expectedCost, 0);
            Assert.AreEqual(0, harness.Inventory.GetDisplayQuantity(type));

            InvokePrivateMethod(buttonView, "OnButtonClick");

            Assert.IsTrue(harness.PopupService.BuyPopupShown);
            InvokePrivateMethod(harness.BuyPopup, "OnBuyCoin");

            Assert.AreEqual(1000 - expectedCost, harness.CoinData.Coin);
            Assert.AreEqual(GameConfigAdapter.BoosterPerPurchase, harness.Inventory.GetDisplayQuantity(type));

            InvokePrivateMethod(buttonView, "OnButtonClick");
            Assert.IsTrue(harness.BoosterManager.IsPreUse);
            Assert.AreEqual(type, harness.BoosterManager.ActiveBooster.BoosterType);

            harness.PreUseUIs[type].TriggerUse();
            Assert.IsFalse(harness.BoosterManager.IsPreUse);
            Assert.AreEqual(0, harness.Inventory.GetDisplayQuantity(type));
        }

        [TestCase(BoosterType.AddSlot)]
        [TestCase(BoosterType.RemoveColor)]
        public void ZeroQuantity_RewardedAdMock_FailDoesNotChangeCoinOrQuantity_SuccessGrantsOneAndUses(BoosterType type)
        {
            var harness = CreateIntegrationHarness(currentLevel: 20, initialCoins: 500);
            var buttonView = harness.ButtonViews[type];

            InvokePrivateMethod(buttonView, "OnButtonClick");
            Assert.IsTrue(harness.PopupService.BuyPopupShown);

            harness.AdsService.ShouldCompleteReward = false;
            InvokePrivateMethod(harness.BuyPopup, "OnBuyAds");

            Assert.AreEqual(500, harness.CoinData.Coin);
            Assert.AreEqual(0, harness.Inventory.GetDisplayQuantity(type));

            harness.AdsService.ShouldCompleteReward = true;
            InvokePrivateMethod(harness.BuyPopup, "OnBuyAds");

            Assert.AreEqual(500, harness.CoinData.Coin);
            Assert.AreEqual(1, harness.Inventory.GetDisplayQuantity(type));

            InvokePrivateMethod(buttonView, "OnButtonClick");
            Assert.IsTrue(harness.BoosterManager.IsPreUse);
            harness.PreUseUIs[type].TriggerUse();
            Assert.AreEqual(0, harness.Inventory.GetDisplayQuantity(type));
        }

        [Test]
        public void UnlockLevels_Level15UnlocksAddSlot_Level18UnlocksRemoveColor_AndDisabledBoostersNeverThrow()
        {
            var harness = CreateIntegrationHarness(currentLevel: 14, initialCoins: 500);
            Assert.AreEqual(15, harness.Inventory.GetUnlockLevel(BoosterType.AddSlot));
            Assert.AreEqual(18, harness.Inventory.GetUnlockLevel(BoosterType.RemoveColor));
            Assert.IsFalse(harness.Inventory.IsUnlocked(BoosterType.AddSlot));
            Assert.IsFalse(harness.Inventory.IsUnlocked(BoosterType.RemoveColor));

            harness.UserData.Level = 15;
            Assert.IsTrue(harness.Inventory.IsUnlocked(BoosterType.AddSlot));
            Assert.IsFalse(harness.Inventory.IsUnlocked(BoosterType.RemoveColor));

            harness.UserData.Level = 17;
            Assert.IsTrue(harness.Inventory.IsUnlocked(BoosterType.AddSlot));
            Assert.IsFalse(harness.Inventory.IsUnlocked(BoosterType.RemoveColor));

            harness.UserData.Level = 18;
            Assert.IsTrue(harness.Inventory.IsUnlocked(BoosterType.AddSlot));
            Assert.IsTrue(harness.Inventory.IsUnlocked(BoosterType.RemoveColor));

            Assert.DoesNotThrow(() =>
            {
                harness.BoosterData.AddQuantity(BoosterType.Undo, 2, "chest");
                harness.BoosterData.AddQuantity(BoosterType.Shuffle, 2, "journey");
                harness.EventBus.Publish(new BoosterPurchasedEvent { type = BoosterType.Undo, quantity = 1, source = "test" });
                harness.EventBus.Publish(new BoosterFlyCompletedEvent { type = BoosterType.Undo });
                harness.EventBus.Publish(new RequestUseBoosterEvent { type = BoosterType.Undo });
                harness.EventBus.Publish(new RequestUseBoosterEvent { type = BoosterType.Shuffle });
            });
            Assert.IsFalse(harness.BoosterManager.IsPreUse);
        }

        private IntegrationHarness CreateIntegrationHarness(int currentLevel, int initialCoins)
        {
            var eventBus = new SimpleEventBus();
            var userData = new FakeUserData { Level = currentLevel };
            var boosterData = new FakeBoosterData();
            var coinData = new FakeCoinData { Coin = initialCoins };
            var adsService = new FakeAdsService { CanShow = true, ShouldCompleteReward = true };
            var statusService = new FakeStatusService();
            var toast = new FakeToast();

            var inventory = new DefaultBoosterInventory(eventBus);
            SetField(inventory, "_boosterData", boosterData);
            SetField(inventory, "_userData", userData);

            var buyPopupGo = new GameObject("BuyBoosterPopup", typeof(RectTransform));
            _createdObjects.Add(buyPopupGo);
            var btnGetMore = CreateChildButton(buyPopupGo.transform, "BtnGetMore");
            var btnBuy = CreateChildButton(buyPopupGo.transform, "BtnBuy");
            var coinBuyText = CreateChildText(buyPopupGo.transform, "CoinBuyText");
            var qtyText = CreateChildText(buyPopupGo.transform, "QtyText");
            var buyPopup = buyPopupGo.AddComponent<BuyBoosterPopup>();
            SetField(buyPopup, "btnGetMore", btnGetMore);
            SetField(buyPopup, "btnBuy", btnBuy);
            SetField(buyPopup, "coinBuyText", coinBuyText);
            SetField(buyPopup, "boosterQuantityText", qtyText);
            SetField(buyPopup, "_gameAdsService", adsService);
            SetField(buyPopup, "_gameCoinData", coinData);
            SetField(buyPopup, "_eventBus", eventBus);

            var popupService = new FakePopupService(buyPopup);
            var managerGo = new GameObject("BoosterManager");
            _createdObjects.Add(managerGo);
            var manager = managerGo.AddComponent<BoosterManager>();
            SetField(manager, "_eventBus", eventBus);
            SetField(manager, "_inventory", inventory);
            SetField(manager, "_toast", toast);
            manager.Initialize();

            foreach (BoosterType activeType in BoosterAvailability.ActiveBoosters)
                boosterData.SetAmount(activeType, 0);

            var stubBoosters = new Dictionary<BoosterType, ABaseBooster>
            {
                { BoosterType.Undo, new ImmediateBooster(BoosterType.Undo) },
                { BoosterType.Shuffle, new ImmediateBooster(BoosterType.Shuffle) },
                { BoosterType.AddSlot, new ImmediateBooster(BoosterType.AddSlot) },
                { BoosterType.RemoveColor, new ImmediateBooster(BoosterType.RemoveColor) }
            };
            foreach (var kvp in stubBoosters)
                kvp.Value.Initialize(manager);
            SetField(manager, "_boosters", stubBoosters);

            var preUseUIs = new Dictionary<BoosterType, FakePreUseUI>();
            var buttonViews = new Dictionary<BoosterType, BoosterButtonView>();
            foreach (BoosterType type in BoosterAvailability.ActiveBoosters)
            {
                var preGo = new GameObject($"PreUse_{type}");
                _createdObjects.Add(preGo);
                var preUI = preGo.AddComponent<FakePreUseUI>();
                preUseUIs[type] = preUI;
                manager.RegisterPreUseUI(type, preUI);

                var btnGo = new GameObject($"Btn_{type}", typeof(RectTransform));
                _createdObjects.Add(btnGo);
                var priceText = CreateChildText(btnGo.transform, "PriceText");
                var view = btnGo.AddComponent<BoosterButtonView>();
                SetField(view, "priceText", priceText);
                SetField(view, "_gameStatusService", statusService);
                SetField(view, "_eventBus", eventBus);
                SetField(view, "_gamePopup", popupService);
                SetField(view, "_toast", toast);
                SetField(view, "_gameAdsService", adsService);
                SetField(view, "_gameCoinData", coinData);
                SetField(view, "_gameBoosterData", boosterData);
                InvokePrivateMethod(view, "Start");
                view.Initialize(type, new BoosterConfig { boosterType = type }, inventory.GetUnlockLevel(type), 0, true, false);
                buttonViews[type] = view;
            }

            return new IntegrationHarness(eventBus, userData, boosterData, coinData, adsService, inventory, buyPopup, popupService, manager, preUseUIs, buttonViews);
        }

        private Button CreateChildButton(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            _createdObjects.Add(go);
            go.transform.SetParent(parent, false);
            return go.GetComponent<Button>();
        }

        private TMP_Text CreateChildText(Transform parent, string name)
        {
            var container = new GameObject(name + "_Root", typeof(RectTransform));
            _createdObjects.Add(container);
            container.transform.SetParent(parent, false);
            var go = new GameObject(name, typeof(RectTransform));
            _createdObjects.Add(go);
            go.transform.SetParent(container.transform, false);
            return go.AddComponent<TextMeshProUGUI>();
        }

        private static void SetField(object target, string name, object value)
        {
            for (Type t = target.GetType(); t != null; t = t.BaseType)
            {
                var f = t.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (f != null) { f.SetValue(target, value); return; }
            }
            Assert.Fail($"Field {name} not found on {target.GetType().Name}");
        }

        private static void InvokePrivateMethod(object target, string name)
        {
            var m = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.IsNotNull(m, $"Method {name} not found on {target.GetType().Name}");
            m.Invoke(target, null);
        }

        private sealed class ImmediateBooster : ABaseBooster
        {
            public ImmediateBooster(BoosterType type) => BoosterType = type;
            public override BoosterType BoosterType { get; }
            public override BoosterTargetKind TargetKind => BoosterTargetKind.None;
            public override BoosterResult Apply(in BoosterTarget t, Action onComplete) { onComplete?.Invoke(); return BoosterResult.Ok; }
        }
    }
}
