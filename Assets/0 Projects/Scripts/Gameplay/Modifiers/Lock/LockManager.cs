using System.Collections.Generic;
using BallSort.Common.Singleton;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LockManager : MonoBehaviourSingleton<LockManager>
    {
        private readonly List<LockHolderModifier> _locks = new();
        private readonly Dictionary<int, LockView> _lockViews = new();

        public void Initialize()
        {
            _locks.Clear();
            _lockViews.Clear();
        }

        public void RegisterLock(LockHolderModifier lockMod)
        {
            if (!_locks.Contains(lockMod))
            {
                _locks.Add(lockMod);
            }
        }

        public void UnregisterLock(LockHolderModifier lockMod)
        {
            _locks.Remove(lockMod);
        }

        public void RegisterLockView(int colorId, LockView lockView)
        {
            _lockViews[colorId] = lockView;
        }

        public void UnregisterLockView(int colorId)
        {
            if (_lockViews.TryGetValue(colorId, out var current) && current != null)
            {
                _lockViews.Remove(colorId);
            }
        }

        public LockView GetLockView(int colorId)
        {
            _lockViews.TryGetValue(colorId, out var lockView);
            return lockView;
        }

        public void Unlock(int colorId)
        {
            // Unlock all matching LockHolderModifiers in the model
            for (int i = 0; i < _locks.Count; i++)
            {
                var lockMod = _locks[i];
                if (lockMod.LockColorId == colorId && !lockMod.IsUnlocked)
                {
                    lockMod.Unlock();
                }
            }
        }
    }
}