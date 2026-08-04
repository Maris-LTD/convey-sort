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
        public static void Screen(string screenName)
        {
            LiveOpsAnalytics.Track(EventName.ScreenView, new Dictionary<string, object>
            {
                [ParamName.ScreenName] = ToSnake(screenName),
            });
        }

        public static void Click(string elementId)
        {
            LiveOpsAnalytics.Track(EventName.UiClick, new Dictionary<string, object>
            {
                [ParamName.ElementId] = elementId,
            });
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
