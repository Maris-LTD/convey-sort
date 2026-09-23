namespace Games.Core.Services
{
    public interface IUiAnalytics
    {
        void Click(string elementId);
        void Screen(string screenName);
        void ScreenBase(string screenName);
        void ScreenBack(string screenName);
    }

    public static class UiElement
    {
        public const string Close = "btn_close";
    }
}
