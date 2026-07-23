namespace BallSort.Gameplay
{
    public class LongMoverGroup
    {
        public int groupId;
        public Mover Leader;   // role 0: front (smaller holder index / leads on spline)
        public Mover Follower; // role 1: back

        public bool IsComplete => Leader != null && Follower != null;

        public int ColorId => Leader?.ColorId ?? Follower?.ColorId ?? -1;

        public Mover Other(Mover mover)
        {
            if (mover == Leader) return Follower;
            if (mover == Follower) return Leader;
            return null;
        }

        public bool Contains(Mover mover) => mover != null && (mover == Leader || mover == Follower);
    }
}
