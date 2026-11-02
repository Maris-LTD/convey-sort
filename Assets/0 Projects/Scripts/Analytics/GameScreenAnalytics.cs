namespace BallSort.Analytics
{
    public static class GameScreenAnalytics
    {
        public static void Screen(string screenName)
        {
            AnalyticsDebug.Log($"screen_view {screenName}");
        }

        public static void ScreenBase(string screenName)
        {
            AnalyticsDebug.Log($"screen_base {screenName}");
        }

        public static void ScreenBack(string popupTypeName)
        {
            AnalyticsDebug.Log($"screen_back {popupTypeName}");
        }

        public static void Click(string elementId)
        {
            AnalyticsDebug.Log($"ui_click {elementId}");
        }
    }
}
