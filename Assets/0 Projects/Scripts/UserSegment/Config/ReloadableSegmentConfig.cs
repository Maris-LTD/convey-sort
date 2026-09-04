namespace BallSort.UserSegment
{
    public interface IConfigVersion
    {
        int Version { get; }
    }

    public class ReloadableSegmentConfig : ISegmentConfig, IConfigVersion
    {
        private readonly ISegmentConfigSource _source;

        private ISegmentConfig _config;
        private int _loadedVersion = -1;

        public ReloadableSegmentConfig(ISegmentConfigSource source)
        {
            _source = source;
        }

        public int Version => _source.Version;

        public float Get(string key, float fallback)
        {
            EnsureLoaded();
            return _config.Get(key, fallback);
        }

        private void EnsureLoaded()
        {
            int version = _source.Version;

            if (_config != null && _loadedVersion == version)
                return;

            _loadedVersion = version;
            _config = new SegmentConfig(_source.GetRawConfig());
        }
    }
}
