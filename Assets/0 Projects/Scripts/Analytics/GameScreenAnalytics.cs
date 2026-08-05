using System.Collections.Generic;
using System.Text;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Helper mỏng bọc SDK cho User Activity: màn hình (screen_view) và click (ui_click).
    /// screen_name/element_id là enum OPEN nên nhận cả giá trị chưa khai; ta chuẩn hoá tên
    /// kiểu PascalCase (vd "NoMovesPopup") -> snake_case ("no_moves_popup") để KHỚP đúng
    /// các hằng ScreenName trong registry (chúng chính là snake_case của tên popup).
    /// </summary>
    public static class GameScreenAnalytics
    {
        // previous_screen là THỦ CÔNG (docs): giữ màn trước để dựng navigation graph.
        private static string _lastScreen;

        public static void Screen(string screenName)
        {
            var snake = ToSnake(screenName);
            var payload = new Dictionary<string, object>
            {
                [ParamName.ScreenName] = snake,
            };
            if (!string.IsNullOrEmpty(_lastScreen))
                payload[ParamName.PreviousScreen] = _lastScreen;

            AnalyticsDebug.Log($"screen_view {snake} (prev={_lastScreen})");
            LiveOpsAnalytics.Track(EventName.ScreenView, payload);
            _lastScreen = snake;
        }

        /// <param name="elementId">Hằng <c>ElementId.*</c> (registry): btn_play/btn_shop/btn_buy_booster...</param>
        public static void Click(string elementId)
        {
            var payload = new Dictionary<string, object>
            {
                [ParamName.ElementId] = elementId,
            };
            if (!string.IsNullOrEmpty(_lastScreen))
                payload[ParamName.ScreenName] = _lastScreen; // gắn ngữ cảnh màn đang xem

            AnalyticsDebug.Log($"ui_click {elementId} (screen={_lastScreen})");
            LiveOpsAnalytics.Track(EventName.UiClick, payload);
        }

        private static string ToSnake(string pascal)
        {
            if (string.IsNullOrEmpty(pascal)) return pascal;
            var sb = new StringBuilder(pascal.Length + 8);
            for (var i = 0; i < pascal.Length; i++)
            {
                var c = pascal[i];
                if (char.IsUpper(c))
                {
                    if (i > 0) sb.Append('_');
                    sb.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}
