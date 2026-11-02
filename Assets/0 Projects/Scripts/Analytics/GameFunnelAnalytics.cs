using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    public static class GameFunnelAnalytics
    {
        public static string ResolveType(string prefabName)
        {
            if (string.IsNullOrEmpty(prefabName)) return null;

            var n = prefabName.Replace("(Clone)", string.Empty)
                .Replace("_", string.Empty).Replace(" ", string.Empty).ToLowerInvariant();

            if (n.Contains("level1") || n.Contains("firstlevel")) return TutorialType.FirstLevel;
            if (n.Contains("undo")) return TutorialType.UndoBooster;
            if (n.Contains("shuffle")) return TutorialType.ShuffleBooster;
            if (n.Contains("addslot")) return TutorialType.AddSlotBooster;
            if (n.Contains("removecolor")) return TutorialType.RemoveColorBooster;

            return null;
        }

        public static void TutorialStart(string tutorialType)
        {
            AnalyticsDebug.Log($"tutorial_start type={tutorialType}");
        }

        public static void TutorialStep(string tutorialType, int step)
        {
            AnalyticsDebug.Log($"tutorial_step type={tutorialType} step={step}");
        }

        public static void TutorialComplete(string tutorialType)
        {
            AnalyticsDebug.Log($"tutorial_complete type={tutorialType}");
        }

        public static void EventJoin(string eventId, bool oncePerSession = false)
        {
            AnalyticsDebug.Log($"liveops_event_join id={eventId}");
        }

        public static void EventComplete(string eventId)
        {
            AnalyticsDebug.Log($"liveops_event_complete id={eventId}");
        }
    }
}
