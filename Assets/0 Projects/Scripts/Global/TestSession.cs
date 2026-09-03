using BallSort.GameData;

namespace BallSort.Global
{
    public static class TestSession
    {
        // LevelData la plain C# object nen reference tinh song sot qua lan load scene Play.
        public static LevelData PendingLevel { get; private set; }

        public static bool HasPendingLevel => PendingLevel != null;

        public static bool IsPlayTest { get; private set; }

        public static void Prepare(LevelData level)
        {
            PendingLevel = level;
            IsPlayTest = true;
            GlobalService.IsTestingMode = true;
        }

        public static LevelData Consume()
        {
            var level = PendingLevel;
            PendingLevel = null;
            return level;
        }

        public static void Clear()
        {
            PendingLevel = null;
            IsPlayTest = false;
        }
    }
}
