using BallSort.Analytics;
using Games.Core;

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
