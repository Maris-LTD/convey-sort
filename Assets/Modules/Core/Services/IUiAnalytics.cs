namespace Games.Core.Services
{
    public interface IUiAnalytics
    {
        void Click(string elementId);
    }

    public static class UiElement
    {
        public const string Close = "btn_close";
    }
}
