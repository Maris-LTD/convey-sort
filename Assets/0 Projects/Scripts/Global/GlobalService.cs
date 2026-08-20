namespace BallSort.Global
{
    public static class GlobalService
    {
        public static bool IsTestingMode { get; set; } = AppBuildVariant.TestToolsEnabled;

        public static bool LoggingEnabled { get; set; } = AppBuildVariant.ConsoleLoggingEnabled;
    }
}
