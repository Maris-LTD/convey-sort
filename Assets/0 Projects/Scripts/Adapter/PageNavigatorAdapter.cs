using System;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class PageNavigatorAdapter : IPageNavigator
    {
        public bool Open(string pageId, bool force = false)
        {
            if (!Enum.TryParse(pageId, true, out PageType pageType))
                return false;

            PageManager.Instance.Open(pageType, force);
            return true;
        }
    }
}
