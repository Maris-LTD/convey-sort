namespace BallSort.Global
{
    public static class GlobalService
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const bool DefaultTestingMode = true;
#else
        private const bool DefaultTestingMode = false;
#endif

        public static bool IsTestingMode { get; set; } = DefaultTestingMode;

        public static bool LoggingEnabled { get; set; } = DefaultTestingMode;
    }
}
