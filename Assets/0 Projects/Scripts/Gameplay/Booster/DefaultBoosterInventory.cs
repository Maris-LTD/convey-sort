using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Gameplay.Events;

namespace BallSort.Gameplay
{
    public class DefaultBoosterInventory : IBoosterInventory, IDisposable
    {
        private readonly Dictionary<BoosterType, int> _unlockLevels = new();
        private readonly IGameBoosterData _boosterData;
        private readonly IGameUserData _userData;
        private readonly IEventBus _eventBus;

        public DefaultBoosterInventory(IGameBoosterData boosterData, IGameUserData userData, IEventBus eventBus)
        {
            _boosterData = boosterData;
            _userData = userData;
            _eventBus = eventBus;

            ParseUnlockLevels();
            InitialBoosterData();

            _eventBus.Subscribe<BoosterConsumedEvent>(OnBoosterConsumed);
        }

        private void ParseUnlockLevels()
        {
            _unlockLevels.Clear();
            var configs = GameConfigAdapter.boosterUnlock.Split('|');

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
                    _boosterData.AddQuantity(boosterType, GameConfigAdapter.defaultBooster);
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

        public void Dispose()
        {
            _eventBus.Unsubscribe<BoosterConsumedEvent>(OnBoosterConsumed);
        }
    }
}
