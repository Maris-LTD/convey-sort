using System;
using System.Collections.Generic;
using MNV;
using VcGame.Adapter;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class DefaultBoosterInventory : IBoosterInventory, IDisposable
    {
        private readonly Dictionary<BoosterType, int> _quantities = new();
        private readonly Dictionary<BoosterType, int> _unlockLevels = new();

        public DefaultBoosterInventory()
        {
            // Initialize with default values for testing
            foreach (BoosterType type in Enum.GetValues(typeof(BoosterType)))
            {
                _quantities[type] = 50;
            }

            ParseUnlockLevels();

            // Subscribe to booster consumed event to decrement quantities
            GameplayEventBus.Subscribe<BoosterConsumedEvent>(OnBoosterConsumed);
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

        public bool IsUnlocked(BoosterType type)
        {
            return GetUnlockLevel(type) <= UserData.Level;
        }

        public int GetQuantity(BoosterType type)
        {
            return _quantities.GetValueOrDefault(type, 0);
        }

        public int GetUnlockLevel(BoosterType type)
        {
            return _unlockLevels.GetValueOrDefault(type, 0);
        }

        private void OnBoosterConsumed(BoosterConsumedEvent evt)
        {
            if (_quantities.ContainsKey(evt.type) && _quantities[evt.type] > 0)
            {
                _quantities[evt.type]--;
                GameplayEventBus.Publish(new BoosterQuantityChangedEvent
                {
                    type = evt.type,
                    quantity = _quantities[evt.type],
                    unlocked = IsUnlocked(evt.type)
                });
            }
        }

        public void Dispose()
        {
            GameplayEventBus.Unsubscribe<BoosterConsumedEvent>(OnBoosterConsumed);
        }
    }
}
