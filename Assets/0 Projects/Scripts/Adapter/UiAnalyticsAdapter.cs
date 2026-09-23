using BallSort.Analytics;
using Games.Core.Services;

namespace BallSort
{
    public class UiAnalyticsAdapter : IUiAnalytics
    {
        public void Click(string elementId)
        {
            GameScreenAnalytics.Click(elementId);
        }

        public void Screen(string screenName)
        {
            GameScreenAnalytics.Screen(screenName);
        }

        public void ScreenBase(string screenName)
        {
            GameScreenAnalytics.ScreenBase(screenName);
        }

        public void ScreenBack(string screenName)
        {
            GameScreenAnalytics.ScreenBack(screenName);
        }
    }
}
