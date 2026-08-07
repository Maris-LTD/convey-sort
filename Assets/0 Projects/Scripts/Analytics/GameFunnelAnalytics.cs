using System.Collections.Generic;
using VCGames.LiveOps.Analytics;
using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    public static class GameFunnelAnalytics
    {
        #region Tutorial
        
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
            
            AnalyticsDebug.Log($"tutorial_type: chưa map prefab '{prefabName}' -> bỏ trống");
            return null;
        }

        public static void TutorialStart(string tutorialType)
        {
            AnalyticsDebug.Log($"tutorial_start type={tutorialType}");
            LiveOpsAnalytics.Track(EventName.TutorialStart, Payload(tutorialType));
        }

        public static void TutorialStep(string tutorialType, int step)
        {
            var p = Payload(tutorialType);
            p[ParamName.Step] = step;
            AnalyticsDebug.Log($"tutorial_step type={tutorialType} step={step}");
            LiveOpsAnalytics.Track(EventName.TutorialStep, p);
        }

        public static void TutorialComplete(string tutorialType)
        {
            AnalyticsDebug.Log($"tutorial_complete type={tutorialType}");
            LiveOpsAnalytics.Track(EventName.TutorialComplete, Payload(tutorialType));
        }

        private static Dictionary<string, object> Payload(string tutorialType)
        {
            var p = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(tutorialType))
                p[ParamName.TutorialType] = tutorialType;
            return p;
        }

        #endregion

        #region LiveOps event

     
        private static readonly HashSet<string> JoinedThisSession = new();

        /// <param name="eventId">Hằng <c>LiveopsEventId.*</c>: magic_streak / journey / weekly_reward.</param>
        /// <param name="oncePerSession">true = bỏ qua nếu event này đã join trong session hiện tại.</param>
        public static void EventJoin(string eventId, bool oncePerSession = false)
        {
            if (oncePerSession && !JoinedThisSession.Add(eventId)) return;

            AnalyticsDebug.Log($"liveops_event_join id={eventId}");
            LiveOpsAnalytics.Track(EventName.LiveopsEventJoin, new Dictionary<string, object>
            {
                [ParamName.LiveopsEventId] = eventId,
            });
        }
        
        public static void EventComplete(string eventId)
        {
            AnalyticsDebug.Log($"liveops_event_complete id={eventId}");
            LiveOpsAnalytics.Track(EventName.LiveopsEventComplete, new Dictionary<string, object>
            {
                [ParamName.LiveopsEventId] = eventId,
            });
        }

        #endregion
    }
}
