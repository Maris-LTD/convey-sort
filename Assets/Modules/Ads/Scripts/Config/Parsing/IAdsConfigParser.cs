using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public interface IAdsConfigParser
    {
        Dictionary<string, List<AdsConfig>> Parse(string raw);
    }
}
