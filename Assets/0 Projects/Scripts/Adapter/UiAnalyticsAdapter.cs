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
    }
}
