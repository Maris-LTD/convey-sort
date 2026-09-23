using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;

namespace BallSort.Gameplay
{
    public class DefaultBoosterInventory : IBoosterInventory, IDisposable
    {
        private readonly Dictionary<BoosterType, int> _unlockLevels = new();
        private readonly Dictionary<BoosterType, int> _displayCache = new();

        private int _unlockLevelsVersion = -1;

        [Inject] private readonly IBallSortBoosterData _boosterData;
        [Inject] private readonly IGameUserData _userData;
        private readonly IEventBus _eventBus;

        public DefaultBoosterInventory(IEventBus eventBus)
        {
            _eventBus = eventBus;
            ParseUnlockLevels();

            _eventBus.Subscribe<BoosterConsumedEvent>(OnBoosterConsumed);
            _eventBus.Subscribe<BoosterPurchasedEvent>(OnBoosterPurchased);
            _eventBus.Subscribe<BoosterItemArrivedEvent>(OnBoosterItemArrived);
            _eventBus.Subscribe<BoosterFlyCompletedEvent>(OnBoosterFlyCompleted);
        }

        private void ParseUnlockLevels()
        {
            _unlockLevelsVersion = GameConfigAdapter.Version;
            _unlockLevels.Clear();
            var configs = GameConfigAdapter.BoosterUnlock.Split('|');

            foreach (var config in configs)
            {
                var parts = config.Split('_');
                if (parts.Length == 2 && int.TryParse(parts[0], out int typeIndex) && int.TryParse(parts[1], out int level))
                {
                    if (typeIndex >= 0 && typeIndex < Enum.GetValues(typeof(BoosterType)).Length)
                    {
                        var boosterType = (BoosterType)typeIndex;
                        _unlockLevels[boosterType] = level;
                    }
                }
            }
        }

        public void InitialBoosterData()
        {
            foreach (BoosterType boosterType in Enum.GetValues(typeof(BoosterType)))
            {
                var boosterData = _boosterData.GetBoosterData(boosterType);
                if (boosterData is { isCollectDefault: false })
                {
                    // Không truyền source: booster tặng lúc mở khoá chưa có Source tương ứng trong
                    // registry, log ra sẽ thành 'unknown'. Giữ nguyên hành vi cũ (không log).
                    _boosterData.AddQuantity(boosterType, GameConfigAdapter.DefaultBooster);
                    boosterData.isCollectDefault = true;
                }
            }
        }

        public bool IsUnlocked(BoosterType type)
        {
            return GetUnlockLevel(type) <= _userData.Level;
        }

        public int GetQuantity(BoosterType type)
        {
            return _boosterData.GetBoosterAmount(type);
        }

        public int GetDisplayQuantity(BoosterType type)
        {
            return Math.Max(0, GetQuantity(type) - _displayCache.GetValueOrDefault(type, 0));
        }

        public int GetUnlockLevel(BoosterType type)
        {
            if (_unlockLevelsVersion != GameConfigAdapter.Version)
                ParseUnlockLevels();

            return _unlockLevels.GetValueOrDefault(type, 0);
        }

        private void OnBoosterConsumed(BoosterConsumedEvent evt)
        {
            if (GetQuantity(evt.type) > 0)
            {
                if (!evt.isFreeBooster)
                {
                    _boosterData.SpendBooster(evt.type, 1,
                        BallSort.Analytics.GameEconomyAnalytics.BoosterSink(evt.type));
                }
                PublishQuantityChanged(evt.type);
            }
        }

        private void OnBoosterPurchased(BoosterPurchasedEvent evt)
        {
            if (evt.quantity <= 0)
                return;

            _boosterData.AddQuantity(evt.type, evt.quantity, evt.source);
            _displayCache[evt.type] = _displayCache.GetValueOrDefault(evt.type, 0) + evt.quantity;
            PublishQuantityChanged(evt.type);
        }

        private void OnBoosterItemArrived(BoosterItemArrivedEvent evt)
        {
            ReleaseCache(evt.type, 1);
        }

        private void OnBoosterFlyCompleted(BoosterFlyCompletedEvent evt)
        {
            ReleaseCache(evt.type, _displayCache.GetValueOrDefault(evt.type, 0));
        }

        private void ReleaseCache(BoosterType type, int amount)
        {
            if (_displayCache.GetValueOrDefault(type, 0) <= 0)
                return;

            _displayCache[type] = Math.Max(0, _displayCache[type] - amount);
            PublishQuantityChanged(type);
        }

        private void PublishQuantityChanged(BoosterType type)
        {
            _eventBus.Publish(new BoosterQuantityChangedEvent
            {
                type = type,
                quantity = GetDisplayQuantity(type),
                unlocked = IsUnlocked(type)
            });
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<BoosterConsumedEvent>(OnBoosterConsumed);
            _eventBus.Unsubscribe<BoosterPurchasedEvent>(OnBoosterPurchased);
            _eventBus.Unsubscribe<BoosterItemArrivedEvent>(OnBoosterItemArrived);
            _eventBus.Unsubscribe<BoosterFlyCompletedEvent>(OnBoosterFlyCompleted);
        }
    }
}
