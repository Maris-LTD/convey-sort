using System;
using System.Collections.Generic;
using System.Reflection;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Games.Core.Events;
using NUnit.Framework;
using UnityEngine;

namespace BallSort.Tests.Editor.Booster
{
    [TestFixture]
    public class BoosterAvailabilityTests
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
        public void ActiveBoosters_ContainsExactlyAddSlotAndRemoveColor()
        {
            IReadOnlyList<BoosterType> active = BoosterAvailability.ActiveBoosters;

            Assert.AreEqual(2, active.Count);
            Assert.Contains(BoosterType.AddSlot, (System.Collections.ICollection)active);
            Assert.Contains(BoosterType.RemoveColor, (System.Collections.ICollection)active);
        }

        [TestCase(BoosterType.AddSlot, true)]
        [TestCase(BoosterType.RemoveColor, true)]
        [TestCase(BoosterType.Undo, false)]
        [TestCase(BoosterType.Shuffle, false)]
        public void IsEnabled_ReturnsExpectedAvailability(BoosterType type, bool expected)
        {
            Assert.AreEqual(expected, BoosterAvailability.IsEnabled(type));
            Assert.AreEqual(expected, BoosterAvailability.IsActive(type));
        }

        [Test]
        public void FilterEnabled_FromAllBoosterTypes_ReturnsOnlyAddSlotAndRemoveColor()
        {
            var allTypes = (BoosterType[])Enum.GetValues(typeof(BoosterType));
            List<BoosterType> filtered = BoosterAvailability.FilterEnabled(allTypes);

            Assert.AreEqual(2, filtered.Count);
            Assert.AreEqual(BoosterType.AddSlot, filtered[0]);
            Assert.AreEqual(BoosterType.RemoveColor, filtered[1]);
        }

        [TestCase(BoosterType.Undo)]
        [TestCase(BoosterType.Shuffle)]
        public void BoosterManager_RequestUseDisabledBooster_RejectsBeforeStateChangeAndDoesNotThrow(BoosterType disabledType)
        {
            var eventBus = new FakeEventBus();
            var inventory = new FakeBoosterInventory();
            var manager = CreateConfiguredBoosterManager(eventBus, inventory, out _);

            var consumedEvents = new List<BoosterConsumedEvent>();
            eventBus.Subscribe<BoosterConsumedEvent>(evt => consumedEvents.Add(evt));

            Assert.DoesNotThrow(() =>
            {
                eventBus.Publish(new RequestUseBoosterEvent
                {
                    type = disabledType,
                    isFreeBooster = false,
                    sourceRect = null
                });
            });

            Assert.IsFalse(manager.IsPreUse);
            Assert.IsNull(manager.ActiveBooster);
            Assert.AreEqual(0, consumedEvents.Count);
        }

        [TestCase(BoosterType.Undo)]
        [TestCase(BoosterType.Shuffle)]
        public void BoosterManager_UseDisabledBoosterWithoutDependencies_DoesNotThrowNullReference(BoosterType disabledType)
        {
            var go = new GameObject("UnconfiguredBoosterManager");
            _createdObjects.Add(go);
            var manager = go.AddComponent<BoosterManager>();

            Assert.DoesNotThrow(() => manager.UseBooster(disabledType, false));
            Assert.IsFalse(manager.IsPreUse);
            Assert.IsNull(manager.ActiveBooster);
        }

        [TestCase(BoosterType.AddSlot)]
        [TestCase(BoosterType.RemoveColor)]
        public void BoosterManager_ActiveBoosters_FollowIdleToPreUseToApplyingFlow(BoosterType activeType)
        {
            var eventBus = new FakeEventBus();
            var inventory = new FakeBoosterInventory();
            var manager = CreateConfiguredBoosterManager(eventBus, inventory, out var preUseUIs);

            var consumedEvents = new List<BoosterConsumedEvent>();
            eventBus.Subscribe<BoosterConsumedEvent>(evt => consumedEvents.Add(evt));

            Assert.IsFalse(manager.IsPreUse);
            Assert.IsNull(manager.ActiveBooster);

            eventBus.Publish(new RequestUseBoosterEvent
            {
                type = activeType,
                isFreeBooster = false,
                sourceRect = null
            });

            Assert.IsTrue(manager.IsPreUse);
            Assert.IsNotNull(manager.ActiveBooster);
            Assert.AreEqual(activeType, manager.ActiveBooster.BoosterType);
            Assert.IsTrue(preUseUIs[activeType].WasShown);

            bool wasApplyingDuringHide = false;
            preUseUIs[activeType].OnHideCalled = () =>
            {
                wasApplyingDuringHide = !manager.IsPreUse && manager.ActiveBooster != null;
            };

            preUseUIs[activeType].TriggerUse();

            Assert.IsTrue(wasApplyingDuringHide);
            Assert.AreEqual(1, consumedEvents.Count);
            Assert.AreEqual(activeType, consumedEvents[0].type);
            Assert.IsFalse(manager.IsPreUse);
            Assert.IsNull(manager.ActiveBooster);
        }

        private BoosterManager CreateConfiguredBoosterManager(
            FakeEventBus eventBus,
            FakeBoosterInventory inventory,
            out Dictionary<BoosterType, FakeBoosterPreUseUI> preUseUIs)
        {
            var go = new GameObject("TestBoosterManager");
            _createdObjects.Add(go);
            var manager = go.AddComponent<BoosterManager>();

            SetPrivateField(manager, "_eventBus", eventBus);
            SetPrivateField(manager, "_inventory", inventory);

            manager.Initialize();

            var boosters = new Dictionary<BoosterType, ABaseBooster>
            {
                { BoosterType.Undo, new StubBooster(BoosterType.Undo) },
                { BoosterType.Shuffle, new StubBooster(BoosterType.Shuffle) },
                { BoosterType.AddSlot, new StubBooster(BoosterType.AddSlot) },
                { BoosterType.RemoveColor, new StubBooster(BoosterType.RemoveColor) }
            };
            foreach (var kvp in boosters)
                kvp.Value.Initialize(manager);

            SetPrivateField(manager, "_boosters", boosters);

            preUseUIs = new Dictionary<BoosterType, FakeBoosterPreUseUI>();
            foreach (BoosterType type in BoosterAvailability.ActiveBoosters)
            {
                var uiGo = new GameObject($"PreUseUI_{type}");
                _createdObjects.Add(uiGo);
                var preUseUI = uiGo.AddComponent<FakeBoosterPreUseUI>();
                preUseUIs[type] = preUseUI;
                manager.RegisterPreUseUI(type, preUseUI);
            }

            return manager;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found");
            field.SetValue(target, value);
        }

        private sealed class StubBooster : ABaseBooster
        {
            public StubBooster(BoosterType type)
            {
                BoosterType = type;
            }

            public override BoosterType BoosterType { get; }
            public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

            public override BoosterResult Apply(in BoosterTarget t, Action onComplete)
            {
                onComplete?.Invoke();
                return BoosterResult.Ok;
            }
        }

        private sealed class FakeBoosterPreUseUI : BoosterPreUseUI
        {
            private Action _onUse;

            public bool WasShown { get; private set; }
            public Action OnHideCalled { get; set; }

            protected override void Awake()
            {
            }

            public override void Show(bool isFreeUse, Action onCancel, Action onUse = null)
            {
                WasShown = true;
                _onUse = onUse;
            }

            public override void Hide(Action onHideComplete = null)
            {
                OnHideCalled?.Invoke();
                onHideComplete?.Invoke();
            }

            public void TriggerUse()
            {
                _onUse?.Invoke();
            }
        }

        private sealed class FakeBoosterInventory : IBoosterInventory
        {
            public bool IsUnlocked(BoosterType type) => true;
            public int GetQuantity(BoosterType type) => 3;
            public int GetDisplayQuantity(BoosterType type) => 3;
            public int GetUnlockLevel(BoosterType type) => 1;
            public void InitialBoosterData() { }
        }

        private sealed class FakeEventBus : IEventBus
        {
            private readonly Dictionary<Type, List<Delegate>> _handlers = new();

            public void Publish<T>(T evt) where T : struct
            {
                if (!_handlers.TryGetValue(typeof(T), out var list))
                    return;

                var snapshot = list.ToArray();
                foreach (var handler in snapshot)
                    ((Action<T>)handler)?.Invoke(evt);
            }

            public void Subscribe<T>(Action<T> handler) where T : struct
            {
                if (!_handlers.TryGetValue(typeof(T), out var list))
                {
                    list = new List<Delegate>();
                    _handlers[typeof(T)] = list;
                }
                list.Add(handler);
            }

            public void Unsubscribe<T>(Action<T> handler) where T : struct
            {
                if (_handlers.TryGetValue(typeof(T), out var list))
                    list.Remove(handler);
            }

            public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct
            {
                Subscribe(listener);
                return new DummyDisposable(() => Unsubscribe(listener));
            }

            public void Clear() => _handlers.Clear();

            private sealed class DummyDisposable : IDisposable
            {
                private readonly Action _onDispose;
                public DummyDisposable(Action onDispose) => _onDispose = onDispose;
                public void Dispose() => _onDispose?.Invoke();
            }
        }
    }
}

