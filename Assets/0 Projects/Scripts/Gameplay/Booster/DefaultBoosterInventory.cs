using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class DefaultBoosterInventory : IBoosterInventory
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

        public void Consume(BoosterType type)
        {
            if (_quantities.ContainsKey(type) && _quantities[type] > 0)
            {
                _quantities[type]--;
                GameplayEventBus.Publish(new BoosterQuantityChangedEvent 
                { 
                    type = type, 
                    quantity = _quantities[type], 
                    unlocked = IsUnlocked(type) 
                });
            }
        }
    }
}
