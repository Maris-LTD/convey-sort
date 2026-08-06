using System.Collections.Generic;
using VCGames.LiveOps.Analytics;
using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    /// <summary>
    /// Hai phễu ngoài vòng đời level: onboarding (tutorial_*) và sự kiện liveops
    /// (liveops_event_join/complete). Bắn qua SDK bằng đúng hằng registry.
    /// </summary>
    public static class GameFunnelAnalytics
    {
        #region Tutorial

        /// <summary>
        /// Suy tutorial_type từ tên prefab tutorial. Không dùng LiveOpsAnalytics.Tutorial.Start()
        /// vì helper đó chốt MỘT LẦN/đời install và không nhận tutorial_type — game này có nhiều
        /// tutorial ở các level khác nhau nên phải tách theo type, dedup để server làm trên
        /// (install_id, tutorial_type).
        /// </summary>
        public static string ResolveType(string prefabName)
        {
            if (string.IsNullOrEmpty(prefabName)) return null;

            var n = prefabName.Replace("(Clone)", string.Empty)
                .Replace("_", string.Empty).Replace(" ", string.Empty).ToLowerInvariant();

            // 5 tuyến của TutorialData.asset (level 1/4/8/15/18). Khớp theo tên prefab GỐC —
            // "removecolor" phải xét TRƯỚC "addslot"/"shuffle" thì thứ tự nào cũng an toàn vì
            // không tên nào là con của tên nào; giữ thứ tự này để đọc theo level.
            if (n.Contains("level1") || n.Contains("firstlevel")) return TutorialType.FirstLevel;
            if (n.Contains("undo")) return TutorialType.UndoBooster;
            if (n.Contains("shuffle")) return TutorialType.ShuffleBooster;
            if (n.Contains("addslot")) return TutorialType.AddSlotBooster;
            if (n.Contains("removecolor")) return TutorialType.RemoveColorBooster;

            // tutorial_type là enum ĐÓNG: giá trị lạ bị gom về 'unknown'. Thêm tuyến tutorial mới
            // -> khai trong registry rồi regen schema TRƯỚC khi map ở đây.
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

        // Journey là màn mở đi mở lại nhiều lần trong một session; join chỉ có nghĩa "lượt tham gia
        // đầu tiên", nên chặn trùng trong session. Magic streak thì StartEvent tự nó đã một lần.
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

        /// <summary>
        /// Hoàn thành sự kiện. Phần thưởng KHÔNG bắn ở đây — nó là resource_earn với
        /// source = journey/magic_streak/liveops_event (RewardGranter đã lo).
        /// </summary>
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
