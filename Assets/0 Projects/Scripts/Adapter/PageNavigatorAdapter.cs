using Games.Core.Services;
using MNV;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class PageNavigatorAdapter : IPageNavigator
    {
        public bool Open(string pageId, bool force = false)
        {
            return PageManager.Instance.Open(pageId, force);
        }
    }
}
