using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public interface ISegmentMatcher
    {
        string Match(string userSegment, IEnumerable<string> configKeys);
    }
}
