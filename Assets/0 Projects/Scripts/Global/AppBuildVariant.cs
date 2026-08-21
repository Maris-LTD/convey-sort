namespace BallSort.Global
{
    public enum BuildVariant
    {
        Product,
        QA,
        Marketing,
    }

    public static class AppBuildVariant
    {
        public static BuildVariant Current { get; } =
#if BUILD_MARKETING
            BuildVariant.Marketing;
#elif BUILD_PRODUCT
            BuildVariant.Product;
#elif BUILD_QA || UNITY_EDITOR
            BuildVariant.QA;
#else
            BuildVariant.Product;
#endif

        public static bool TestToolsEnabled => Current != BuildVariant.Product;

        public static bool DebugConsoleEnabled => Current == BuildVariant.QA;

        public static bool AdsEnabledByDefault => Current != BuildVariant.Marketing;

        public static bool TutorialEnabledByDefault => Current != BuildVariant.Marketing;

        public static bool OutGameEnabled => Current != BuildVariant.Marketing;

        public static bool IapEnabled => Current != BuildVariant.Marketing;

        public static bool TrackingEnabled => Current != BuildVariant.Marketing;

        public static bool ConsoleLoggingEnabled => Current != BuildVariant.Product;

        public static bool QuickSpamUiGateEnabled => Current != BuildVariant.Marketing;
    }
}
