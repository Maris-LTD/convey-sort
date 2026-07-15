using UnityEngine;

namespace BallSort.UserSegment
{
    public interface IDeviceInfoProvider
    {
        RuntimePlatform Platform { get; }
        string CountryCode { get; }
    }
}
