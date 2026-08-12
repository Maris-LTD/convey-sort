namespace BallSort.Gameplay
{
    public interface ILongMoverManager
    {
        void Initialize();
        LongMoverGroup GetGroup(int groupId);
        
        int CountPendingPairs(int colorMatchId, Holder targetHolder);
    }
}
