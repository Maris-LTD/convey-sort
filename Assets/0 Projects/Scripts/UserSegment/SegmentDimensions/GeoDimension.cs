namespace BallSort.UserSegment
{
    public class GeoDimension : ISegmentDimension
    {
        private const string Prefix = "G_";
        private const string Unknown = Prefix + "Unknown";

        private readonly IDeviceInfoProvider _device;

        public GeoDimension(IDeviceInfoProvider device)
        {
            _device = device;
        }

        public string Resolve(SegmentTrackingData data)
        {
            var code = _device.CountryCode;
            if (string.IsNullOrEmpty(code))
                return Unknown;

            return Prefix + code.ToUpperInvariant();
        }
    }
}
