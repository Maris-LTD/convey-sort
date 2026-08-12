using System.Collections.Generic;
using System.Text;
using VCGames.LiveOps.Analytics;
using Game = VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    public static class GameScreenAnalytics
    {
        private static string _lastScreen;

        private static string _baseScreen;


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
            // Tab thứ 5 chưa có nội dung (GameObject `CommingSoon`). Tên enum còn là tên tạm của
            // game team — map ở đây thay vì đổi enum, để tên tạm không chảy thẳng vào screen_name.
            ["SomethingIdkReplaceLater"] = Game.ScreenName.ComingSoon,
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
            
            if (snake == _lastScreen)
                return;

            Emit(snake);
        }

     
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
