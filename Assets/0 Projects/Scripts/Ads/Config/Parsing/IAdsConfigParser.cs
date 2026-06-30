using System.Collections.Generic;

namespace BallSort
{
    public interface IAdsConfigParser
    {
        Dictionary<string, List<AdsConfig>> Parse(string raw);
    }
}
