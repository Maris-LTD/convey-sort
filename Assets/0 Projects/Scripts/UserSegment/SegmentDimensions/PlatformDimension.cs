using UnityEngine;

namespace BallSort.UserSegment
{
    public class PlatformDimension : ISegmentDimension
    {
        private const string Prefix = "P_";

        private const string Android = Prefix + "Android";
        private const string Ios = Prefix + "Ios";
        private const string Unknown = Prefix + "Unknown";

        private readonly IDeviceInfoProvider _device;

        public PlatformDimension(IDeviceInfoProvider device)
        {
            _device = device;
        }

        public string Resolve(SegmentTrackingData data)
        {
            switch (_device.Platform)
            {
                case RuntimePlatform.Android:
                    return Android;
                case RuntimePlatform.IPhonePlayer:
                    return Ios;
                default:
                    return Unknown;
            }
        }
    }
}
