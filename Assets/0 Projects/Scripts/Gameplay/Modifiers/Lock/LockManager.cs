using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class LockManager : ILockManager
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

        // Chỉ xóa khi đúng instance đang giữ slot màu đó, tránh Unbind của lock cũ hạ mất lock mới cùng màu.
        public void UnregisterLockView(int colorId, LockView lockView)
        {
            if (_lockViews.TryGetValue(colorId, out var current) && current == lockView)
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
