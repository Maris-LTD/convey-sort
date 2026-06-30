using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class DefaultBoosterInventory : IBoosterInventory, IDisposable
    {
        private readonly Dictionary<BoosterType, int> _unlockLevels = new();
        
        [Inject] private readonly IGameBoosterData _boosterData;
        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IEventBus _eventBus;

        public DefaultBoosterInventory()
        {
            ParseUnlockLevels();
            InitialBoosterData();

            _eventBus.Subscribe<BoosterConsumedEvent>(OnBoosterConsumed);
            _eventBus.Subscribe<BoosterPurchasedEvent>(OnBoosterPurchased);
        }

        private void ParseUnlockLevels()
        {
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

        private void InitialBoosterData()
        {
            foreach (BoosterType boosterType in Enum.GetValues(typeof(BoosterType)))
            {
                var boosterData = _boosterData.GetBoosterData(boosterType);
                if (boosterData is { isCollectDefault: false })
                {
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

        public int GetUnlockLevel(BoosterType type)
        {
            return _unlockLevels.GetValueOrDefault(type, 0);
        }

        private void OnBoosterConsumed(BoosterConsumedEvent evt)
        {
            if (GetQuantity(evt.type) > 0)
            {
                if (!evt.isFreeBooster)
                {
                    _boosterData.SpendBooster(evt.type, 1);
                }
                _eventBus.Publish(new BoosterQuantityChangedEvent
                {
                    type = evt.type,
                    quantity = GetQuantity(evt.type),
                    unlocked = IsUnlocked(evt.type)
                });
            }
        }

        private void OnBoosterPurchased(BoosterPurchasedEvent evt)
        {
            if (evt.quantity <= 0)
                return;

            _boosterData.AddQuantity(evt.type, evt.quantity);
            _eventBus.Publish(new BoosterQuantityChangedEvent
            {
                type = evt.type,
                quantity = GetQuantity(evt.type),
                unlocked = IsUnlocked(evt.type)
            });
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<BoosterConsumedEvent>(OnBoosterConsumed);
            _eventBus.Unsubscribe<BoosterPurchasedEvent>(OnBoosterPurchased);
        }
    }
}
