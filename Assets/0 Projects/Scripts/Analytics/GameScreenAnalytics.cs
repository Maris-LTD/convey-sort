using System.Collections.Generic;
using System.Text;
using VCGames.LiveOps.Analytics;
using Game = VCGames.LiveOps.Analytics.Game;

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

        // Màn NỀN đang mở (Home/InGame/page) — KHÔNG phải popup. Cần để lúc đóng popup cuối cùng
        // biết quay về đâu; thiếu nó thì _lastScreen dính lại popup vừa tắt và mọi ui_click sau đó
        // bị gán sai màn.
        private static string _baseScreen;

        // Tên CLASS không snake ra đúng hằng registry. Không đổi tên class vì prefab tham chiếu
        // script theo tên đó — đổi là vỡ tham chiếu; map ở đây rẻ hơn và không rủi ro.
        //   LoadingPopup    -> loading            (registry chỉ có 'loading')
        //   PopupSettings   -> settings           (class đặt ngược, file tên SettingsPopup.cs)
        //   MagicStreakPopUp-> magic_streak_popup (chữ 'U' hoa làm ToSnake cắt thành pop_up)
        private static readonly Dictionary<string, string> ScreenNameOverrides = new()
        {
            ["LoadingPopup"] = Game.ScreenName.Loading,
            ["PopupSettings"] = Game.ScreenName.Settings,
            ["MagicStreakPopUp"] = Game.ScreenName.MagicStreakPopup,
            // Pre-use popup của booster: tên class ngắn hơn hằng registry.
            ["AddSlotBoosterPreUI"] = Game.ScreenName.AddSlotPreUsePopup,
            ["RemoveColorBoosterPreUI"] = Game.ScreenName.RemoveColorPreUsePopup,
            ["ShuffleBoosterPreUI"] = Game.ScreenName.ShuffleBoosterPreUsePopup,
            ["UndoBoosterPreUI"] = Game.ScreenName.UndoBoosterPreUsePopup,
        };

        private static string Resolve(string typeName)
        {
            if (!string.IsNullOrEmpty(typeName) && ScreenNameOverrides.TryGetValue(typeName, out var mapped))
                return mapped;
            return ToSnake(typeName);
        }

        public static void Screen(string screenName) => Emit(Resolve(screenName));

        /// <summary>Màn nền (Home/InGame/page của PageManager). Nhớ lại để popup đóng thì quay về đúng chỗ.</summary>
        public static void ScreenBase(string screenName)
        {
            var snake = Resolve(screenName);
            _baseScreen = snake;

            // Chặn trùng: màn nền được chốt từ nhiều chỗ độc lập (PlaySceneController.GotoOutGame
            // và PageManager.Start cùng khai Home, thứ tự Start() giữa chúng không xác định), nên
            // không chặn thì một lần vào Home ra hai screen_view, cái sau còn có previous_screen=home.
            if (snake == _lastScreen)
                return;

            Emit(snake);
        }

        /// <summary>
        /// Popup vừa đóng -> log lại màn ĐANG thực sự hiển thị. <paramref name="popupTypeName"/> là popup
        /// còn lại dưới stack; null = không còn popup nào mở (quay về màn nền).
        /// </summary>
        public static void ScreenBack(string popupTypeName)
        {
            var target = string.IsNullOrEmpty(popupTypeName) ? _baseScreen : Resolve(popupTypeName);
            if (string.IsNullOrEmpty(target)) return;   // chưa biết màn nền -> không đoán bừa
            if (target == _lastScreen) return;          // đang ở đúng màn rồi -> khỏi log trùng
            Emit(target);
        }

        private static void Emit(string snake)
        {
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
