using System;
using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class DefaultBoosterInventory : IBoosterInventory, IDisposable
    {
        private readonly Dictionary<BoosterType, int> _quantities = new();
        private readonly Dictionary<BoosterType, bool> _unlocked = new();

        public DefaultBoosterInventory()
        {
            // Initialize with default values for testing
            foreach (BoosterType type in System.Enum.GetValues(typeof(BoosterType)))
            {
                _quantities[type] = 5;
                _unlocked[type] = true;
            }

            // Subscribe to booster consumed event to decrement quantities
            GameplayEventBus.Subscribe<BoosterConsumedEvent>(OnBoosterConsumed);
        }

        public bool IsUnlocked(BoosterType type)
        {
            return _unlocked.TryGetValue(type, out var val) && val;
        }

        public int GetQuantity(BoosterType type)
        {
            return _quantities.TryGetValue(type, out var val) ? val : 0;
        }

        public int GetUnlockLevel(BoosterType type)
        {
            return 1;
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
