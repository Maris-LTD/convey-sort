namespace BallSort.LevelBalance
{
    public readonly struct LevelRange
    {
        public LevelRange(int from, int to)
        {
            From = from;
            To = to;
        }

        public int From { get; }
        public int To { get; }

        public bool Contains(int level)
        {
            return level >= From && level <= To;
        }
    }
}
