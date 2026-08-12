namespace BallSort.Gameplay
{
    public interface IChainedMoverManager
    {
        void Initialize();
        ChainedGroup GetGroup(int groupId);
    }
}
