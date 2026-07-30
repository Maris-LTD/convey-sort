namespace BallSort.Gameplay
{
    public interface ILockManager
    {
        void Initialize();
        void RegisterLock(LockHolderModifier lockMod);
        void UnregisterLock(LockHolderModifier lockMod);
        void RegisterLockView(int colorId, LockView lockView);
        void UnregisterLockView(int colorId, LockView lockView);
        LockView GetLockView(int colorId);
        void Unlock(int colorId);
    }
}
