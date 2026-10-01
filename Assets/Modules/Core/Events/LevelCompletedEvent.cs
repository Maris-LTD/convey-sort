namespace Games.Core.Events
{
    public struct LevelCompletedEvent
    {
        public int Level;
        public bool FirstTry;
        public int Difficulty;
    }
}
