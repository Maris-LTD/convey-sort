namespace BallSort.Gameplay
{
    public interface IFrozenManager
    {
        void Initialize();
        FrozenGroup GetFrozen(int frozenGroup);
    }
}
