using System.Collections.Generic;

namespace BallSort
{
    public interface ISegmentMatcher
    {
        string Match(string userSegment, IEnumerable<string> configKeys);
    }
}
