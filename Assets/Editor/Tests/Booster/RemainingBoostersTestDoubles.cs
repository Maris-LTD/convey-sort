using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.Gameplay.Services;
using Games.Core.Economy;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Ui;
using MNV;
using UnityEngine;

namespace BallSort.Tests.Editor.Booster
{
    internal sealed class IntegrationHarness
    {
        public SimpleEventBus EventBus { get; }
        public FakeUserData UserData { get; }
        public FakeBoosterData BoosterData { get; }
        public FakeCoinData CoinData { get; }
        public FakeAdsService AdsService { get; }
        public DefaultBoosterInventory Inventory { get; }
        public BuyBoosterPopup BuyPopup { get; }
        public FakePopupService PopupService { get; }
        public BoosterManager BoosterManager { get; }
        public Dictionary<BoosterType, FakePreUseUI> PreUseUIs { get; }
        public Dictionary<BoosterType, BoosterButtonView> ButtonViews { get; }

        public IntegrationHarness(
            SimpleEventBus eventBus,
            FakeUserData userData,
            FakeBoosterData boosterData,
            FakeCoinData coinData,
            FakeAdsService adsService,
            DefaultBoosterInventory inventory,
            BuyBoosterPopup buyPopup,
            FakePopupService popupService,
            BoosterManager boosterManager,
            Dictionary<BoosterType, FakePreUseUI> preUseUIs,
            Dictionary<BoosterType, BoosterButtonView> buttonViews)
        {
            EventBus = eventBus;
            UserData = userData;
            BoosterData = boosterData;
            CoinData = coinData;
            AdsService = adsService;
            Inventory = inventory;
            BuyPopup = buyPopup;
            PopupService = popupService;
            BoosterManager = boosterManager;
            PreUseUIs = preUseUIs;
            ButtonViews = buttonViews;
        }
    }

    internal sealed class FakePreUseUI : BoosterPreUseUI
    {
        private Action _onUse;
        protected override void Awake() { }
        public override void Show(bool isFreeUse, Action onCancel, Action onUse = null) => _onUse = onUse;
        public override void Hide(Action onHideComplete = null) => onHideComplete?.Invoke();
        public void TriggerUse() => _onUse?.Invoke();
    }

    internal sealed class SimpleEventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new();

        public void Publish<T>(T evt) where T : struct
        {
            if (!_handlers.TryGetValue(typeof(T), out var list)) return;
            foreach (var h in list.ToArray())
                ((Action<T>)h)?.Invoke(evt);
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
            return new CallbackDisposable(() => Unsubscribe(listener));
        }

        public void Clear() => _handlers.Clear();

        private sealed class CallbackDisposable : IDisposable
        {
            private readonly Action _dispose;
            public CallbackDisposable(Action dispose) => _dispose = dispose;
            public void Dispose() => _dispose?.Invoke();
        }
    }

    internal sealed class FakeUserData : IGameUserData
    {
        public string UserName => "Test";
        public int Level { get; set; } = 1;
        public int AvatarId => 0;
        public string WinRate => "100%";
        public int FirstTryWinRate => 1;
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

    internal sealed class FakeBoosterData : IBallSortBoosterData
    {
        private readonly Dictionary<BoosterType, BoosterData> _data = new()
        {
            { BoosterType.Undo, new BoosterData() },
            { BoosterType.Shuffle, new BoosterData() },
            { BoosterType.AddSlot, new BoosterData() },
            { BoosterType.RemoveColor, new BoosterData() }
        };

        public event Action OnBoosterChange;

        public BoosterData GetBoosterData(BoosterType boosterType) => _data[boosterType];
        public int GetBoosterAmount(BoosterType boosterType) => _data[boosterType].quantity;
        public void SetAmount(BoosterType type, int amount) => _data[type].quantity = amount;

        public void AddQuantity(BoosterType boosterType, int quantity, string source = null, bool addToCache = false)
        {
            _data[boosterType].quantity += quantity;
            OnBoosterChange?.Invoke();
        }

        public void SpendBooster(BoosterType boosterType, int quantity, string sink = null)
        {
            _data[boosterType].quantity = Math.Max(0, _data[boosterType].quantity - quantity);
            OnBoosterChange?.Invoke();
        }

        public int GetAmount(ItemType boosterItem) =>
            BoosterItemMap.TryGet(boosterItem, out var t) ? GetBoosterAmount(t) : 0;

        public void AddQuantity(ItemType boosterItem, int quantity, string source = null, bool addToCache = false)
        {
            if (BoosterItemMap.TryGet(boosterItem, out var t))
                AddQuantity(t, quantity, source, addToCache);
        }
    }

    internal sealed class FakeCoinData : IGameCoinData
    {
        public int Coin { get; set; }
        public int DisplayCoin => Coin;
        public int CachedCoin => 0;
        public bool IsCollectDefaultCoin { get; set; }
        public event Action OnCoinChange;

        public void AddCoin(int amount, bool isEventCallLater = false, bool isSaveDataNow = true, bool addToCache = false, string source = null)
        {
            Coin += amount;
            OnCoinChange?.Invoke();
        }

        public bool SpendCoin(int amount, string sink = null)
        {
            if (Coin < amount) return false;
            Coin -= amount;
            OnCoinChange?.Invoke();
            return true;
        }

        public void ReleaseCache(int amount) { }
        public void NotifyResourcesChanged() => OnCoinChange?.Invoke();
    }

    internal sealed class FakeAdsService : IGameAds
    {
        public bool CanShow { get; set; } = true;
        public bool ShouldCompleteReward { get; set; } = true;

        public bool CanShowReward(string placement) => CanShow;
        public void NotifyRewardOffered(string placement) { }

        public bool TryShowReward(string placement, Action onComplete, Action onFail)
        {
            if (!CanShow)
            {
                onFail?.Invoke();
                return false;
            }
            if (ShouldCompleteReward) onComplete?.Invoke();
            else onFail?.Invoke();
            return ShouldCompleteReward;
        }

        public bool TryShowInter(string placement, Action onComplete, Action onFail) => false;
    }

    internal sealed class FakePopupService : IGamePopup
    {
        private readonly BuyBoosterPopup _buyPopup;
        public bool BuyPopupShown { get; private set; }

        public FakePopupService(BuyBoosterPopup buyPopup) => _buyPopup = buyPopup;

        public T Get<T>() where T : PopupBase => _buyPopup as T;

        public T Show<T>() where T : PopupBase
        {
            if (typeof(T) == typeof(BuyBoosterPopup)) BuyPopupShown = true;
            return _buyPopup as T;
        }

        public void Hide<T>() where T : PopupBase { }
        public void Hide(PopupBase popup) { }
        public bool IsShowing<T>() where T : PopupBase => false;
        public bool IsVisible<T>() where T : PopupBase => false;
        public bool IsAnyVisible() => false;
    }

    internal sealed class FakeStatusService : IGameStatusService
    {
        public GameStatus CurrentStatus => GameStatus.InGame;
        public bool IsInputLocked { get; set; }
        public int GetReleasingHoldersCount() => 0;
        public void SetGameLose() { }
        public void SetUp() { }
        public void Clear() { }
    }

    internal sealed class FakeToast : IGameToast
    {
        public void Show(string message, float duration = 2f) { }
    }
}
