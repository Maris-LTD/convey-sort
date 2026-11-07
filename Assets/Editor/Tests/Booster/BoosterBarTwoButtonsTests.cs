using System;
using System.Collections.Generic;
using System.Reflection;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using BallSort.Tutorial;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace BallSort.Tests.Editor.Booster
{
    [TestFixture]
    public class BoosterBarTwoButtonsTests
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

        [Test]
        public void BoosterButtonContainer_Initialize_HidesUndoShuffleAndKeepsAddSlotRemoveColorActive()
        {
            var container = CreateBoosterBarSetup(out var views, out var popup, out _, out var requestBus);

            Assert.DoesNotThrow(() => container.Initialize());

            Assert.IsFalse(views[BoosterType.Undo].gameObject.activeSelf);
            Assert.IsFalse(views[BoosterType.Shuffle].gameObject.activeSelf);
            Assert.IsTrue(views[BoosterType.AddSlot].gameObject.activeSelf);
            Assert.IsTrue(views[BoosterType.RemoveColor].gameObject.activeSelf);

            Assert.AreEqual(2, popup.RequestedTypes.Count);
            Assert.Contains(typeof(AddSlotBoosterPreUI), popup.RequestedTypes);
            Assert.Contains(typeof(RemoveColorBoosterPreUI), popup.RequestedTypes);

            Assert.IsFalse(requestBus.Request<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(
                new GetBoosterButtonRectRequest { BoosterType = BoosterType.Undo }).Found);
            Assert.IsFalse(requestBus.Request<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(
                new GetBoosterButtonRectRequest { BoosterType = BoosterType.Shuffle }).Found);
            Assert.IsTrue(requestBus.Request<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(
                new GetBoosterButtonRectRequest { BoosterType = BoosterType.AddSlot }).Found);
            Assert.IsTrue(requestBus.Request<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(
                new GetBoosterButtonRectRequest { BoosterType = BoosterType.RemoveColor }).Found);
        }

        [TestCase(BoosterType.Undo)]
        [TestCase(BoosterType.Shuffle)]
        public void ClickBoosterButtonStep_DisabledBooster_SkipsImmediatelyAndUnlocksInput(BoosterType disabledType)
        {
            var stepGo = new GameObject($"Step_{disabledType}", typeof(RectTransform));
            _createdObjects.Add(stepGo);
            var step = stepGo.AddComponent<ClickBoosterButtonStep>();

            var statusService = new FakeGameStatusService { IsInputLocked = true };
            SetPrivateField(step, "boosterType", disabledType);
            SetPrivateField(step, "_gameStatusService", statusService);
            SetPrivateField(step, "_eventBus", new FakeEventBus());

            bool nextStepCalled = false;
            step.onNextStep += () =>
            {
                nextStepCalled = true;
                step.End();
            };

            Assert.DoesNotThrow(() => step.Run());
            Assert.IsTrue(nextStepCalled);
            Assert.IsFalse(statusService.IsInputLocked);
            Assert.IsFalse(step.gameObject.activeSelf);
        }

        [Test]
        public void TutorialDataAsset_DisablesLevel4And8AndKeepsLevel15And18()
        {
            var tutorialDb = AssetDatabase.LoadAssetAtPath<TutorialDatabase>("Assets/0 Projects/Data/TutorialData.asset");
            Assert.IsNotNull(tutorialDb);
            Assert.IsNull(tutorialDb.GetInstance(4));
            Assert.IsNull(tutorialDb.GetInstance(8));

            var level15Tut = tutorialDb.GetInstance(15);
            var level18Tut = tutorialDb.GetInstance(18);
            Assert.IsNotNull(level15Tut);
            Assert.IsNotNull(level18Tut);

            Assert.AreEqual(BoosterType.AddSlot, level15Tut.GetComponentInChildren<ClickBoosterButtonStep>(true).BoosterType);
            Assert.AreEqual(BoosterType.RemoveColor, level18Tut.GetComponentInChildren<ClickBoosterButtonStep>(true).BoosterType);
        }

        [Test]
        public void FeatureDatabaseAsset_AndNewFeatureIntro_ExcludesUndoAndShufflePopupAtLevel4And8()
        {
            var featureDb = AssetDatabase.LoadAssetAtPath<Games.Modules.GameFlow.FeatureDatabase>(
                "Assets/Modules/GameFlow/Data/FeatureDatabase.asset");
            Assert.IsNotNull(featureDb);

            foreach (var f in featureDb.Features)
            {
                Assert.IsNotNull(f);
                Assert.AreNotEqual(3, f.unlockAtLevel, "Level 4 (unlockAtLevel 3) Undo Booster feature should be removed");
                Assert.AreNotEqual(7, f.unlockAtLevel, "Level 8 (unlockAtLevel 7) Shuffle Booster feature should be removed");
                StringAssert.DoesNotContain("Undo", f.featureName);
                StringAssert.DoesNotContain("Shuffle", f.featureName);
            }

            var presenterGo = new GameObject("NewFeatureIntroPresenter");
            _createdObjects.Add(presenterGo);
            var presenter = presenterGo.AddComponent<NewFeatureIntroPresenter>();
            SetPrivateField(presenter, "featureDatabase", featureDb);

            Assert.IsFalse(presenter.TryShow(4, null, null));
            Assert.IsFalse(presenter.TryShow(8, null, null));
        }

        private BoosterButtonContainer CreateBoosterBarSetup(
            out Dictionary<BoosterType, BoosterButtonView> views,
            out StrictFakeGamePopup popup,
            out BoosterManager boosterManager,
            out IRequestBus requestBus)
        {
            var rootGo = new GameObject("BoosterContainer", typeof(RectTransform));
            _createdObjects.Add(rootGo);
            var container = rootGo.AddComponent<BoosterButtonContainer>();

            var configData = ScriptableObject.CreateInstance<BoosterConfigData>();
            configData.configs = new List<BoosterConfig>
            {
                new() { boosterType = BoosterType.Undo },
                new() { boosterType = BoosterType.Shuffle },
                new() { boosterType = BoosterType.AddSlot },
                new() { boosterType = BoosterType.RemoveColor }
            };

            views = new Dictionary<BoosterType, BoosterButtonView>();
            var mappings = new List<ButtonMapping>();
            foreach (BoosterType type in Enum.GetValues(typeof(BoosterType)))
            {
                var btnGo = new GameObject($"Btn_{type}", typeof(RectTransform));
                _createdObjects.Add(btnGo);
                btnGo.transform.SetParent(rootGo.transform, false);
                btnGo.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, 200f);

                var priceGo = new GameObject($"Price_{type}", typeof(RectTransform));
                _createdObjects.Add(priceGo);
                priceGo.transform.SetParent(btnGo.transform, false);
                var priceText = priceGo.AddComponent<TextMeshProUGUI>();

                var view = btnGo.AddComponent<BoosterButtonView>();
                SetPrivateField(view, "priceText", priceText);
                views[type] = view;
                mappings.Add(new ButtonMapping { type = type, buttonView = view });
            }

            var eventBus = new FakeEventBus();
            var addSlotPreGo = new GameObject("AddSlotPreUI");
            _createdObjects.Add(addSlotPreGo);
            var addSlotPreUI = addSlotPreGo.AddComponent<AddSlotBoosterPreUI>();
            SetPrivateField(addSlotPreUI, "_eventBus", eventBus);

            var removeColorPreGo = new GameObject("RemoveColorPreUI");
            _createdObjects.Add(removeColorPreGo);
            var removeColorPreUI = removeColorPreGo.AddComponent<RemoveColorBoosterPreUI>();
            SetPrivateField(removeColorPreUI, "_eventBus", eventBus);

            popup = new StrictFakeGamePopup(addSlotPreUI, removeColorPreUI);

            var managerGo = new GameObject("BoosterManager");
            _createdObjects.Add(managerGo);
            boosterManager = managerGo.AddComponent<BoosterManager>();
            SetPrivateField(boosterManager, "_eventBus", eventBus);
            SetPrivateField(boosterManager, "_inventory", new FakeBoosterInventory());
            boosterManager.Initialize();

            requestBus = new FakeRequestBus();
            SetPrivateField(container, "configData", configData);
            SetPrivateField(container, "buttonMappings", mappings);
            SetPrivateField(container, "_gamePopup", popup);
            SetPrivateField(container, "_requestBus", requestBus);
            SetPrivateField(container, "_inventory", new FakeBoosterInventory());
            SetPrivateField(container, "_boosterManager", boosterManager);

            return container;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            Type type = target.GetType();
            FieldInfo field = null;
            while (type != null && field == null)
            {
                field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
                type = type.BaseType;
            }
            Assert.IsNotNull(field, $"Field '{fieldName}' not found");
            field.SetValue(target, value);
        }

        private sealed class StrictFakeGamePopup : IGamePopup
        {
            private readonly AddSlotBoosterPreUI _addSlotPreUI;
            private readonly RemoveColorBoosterPreUI _removeColorPreUI;
            public List<Type> RequestedTypes { get; } = new();

            public StrictFakeGamePopup(AddSlotBoosterPreUI addSlotPreUI, RemoveColorBoosterPreUI removeColorPreUI)
            {
                _addSlotPreUI = addSlotPreUI;
                _removeColorPreUI = removeColorPreUI;
            }

            public T Get<T>() where T : PopupBase
            {
                RequestedTypes.Add(typeof(T));
                if (typeof(T) == typeof(AddSlotBoosterPreUI)) return _addSlotPreUI as T;
                if (typeof(T) == typeof(RemoveColorBoosterPreUI)) return _removeColorPreUI as T;
                throw new InvalidOperationException($"Unexpected PreUseUI requested: {typeof(T).Name}");
            }

            public T Show<T>() where T : PopupBase => Get<T>();
            public void Hide<T>() where T : PopupBase { }
            public void Hide(PopupBase popup) { }
            public bool IsShowing<T>() where T : PopupBase => false;
            public bool IsVisible<T>() where T : PopupBase => false;
            public bool IsAnyVisible() => false;
        }

        private sealed class FakeGameStatusService : IGameStatusService
        {
            public GameStatus CurrentStatus { get; set; } = GameStatus.InGame;
            public bool IsInputLocked { get; set; }
            public int GetReleasingHoldersCount() => 0;
            public void SetGameLose() { }
            public void SetUp() { }
            public void Clear() => IsInputLocked = false;
        }

        private sealed class FakeBoosterInventory : IBoosterInventory
        {
            public bool IsUnlocked(BoosterType type) => true;
            public int GetQuantity(BoosterType type) => 2;
            public int GetDisplayQuantity(BoosterType type) => 2;
            public int GetUnlockLevel(BoosterType type) => 15;
            public void InitialBoosterData() { }
        }

        private sealed class FakeEventBus : IEventBus
        {
            public void Publish<T>(T evt) where T : struct { }
            public void Subscribe<T>(Action<T> handler) where T : struct { }
            public void Unsubscribe<T>(Action<T> handler) where T : struct { }
            public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct => null;
            public void Clear() { }
        }

        private sealed class FakeRequestBus : IRequestBus
        {
            private readonly RequestBus _bus = new();
            public void RegisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler) => _bus.RegisterHandler(handler);
            public void UnregisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler) => _bus.UnregisterHandler(handler);
            public IDisposable RegisterHandlerAsDisposable<TRequest, TResponse>(Func<TRequest, TResponse> handler) => _bus.RegisterHandlerAsDisposable(handler);
            public TResponse Request<TRequest, TResponse>(TRequest request) => _bus.Request<TRequest, TResponse>(request);
            public bool TryRequest<TRequest, TResponse>(TRequest request, out TResponse response) => _bus.TryRequest(request, out response);
            public void Clear() => _bus.Clear();
        }
    }
}
