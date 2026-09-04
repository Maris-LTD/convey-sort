namespace BallSort.UserSegment
{
    public class SegmentService : ISegmentService
    {
        private readonly ISegmentTrackingStore _store;
        private readonly ISegmentKeyBuilder _builder;
        private readonly IConfigVersion _configVersion;

        private string _cache;
        private bool _dirty = true;
        private int _lastConfigVersion = -1;

        public SegmentService(ISegmentTrackingStore store, ISegmentKeyBuilder builder,
            IConfigVersion configVersion = null)
        {
            _store = store;
            _builder = builder;
            _configVersion = configVersion;
            _store.Changed += OnStoreChanged;
        }

        public string Segment
        {
            get
            {
                if (_configVersion != null && _configVersion.Version != _lastConfigVersion)
                {
                    _lastConfigVersion = _configVersion.Version;
                    _dirty = true;
                }

                if (_dirty)
                {
                    _cache = _builder.Build(_store.Data);
                    _dirty = false;
                }

                return _cache;
            }
        }

        private void OnStoreChanged()
        {
            _dirty = true;
        }
    }
}
