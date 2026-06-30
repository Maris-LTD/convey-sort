namespace BallSort.UserSegment
{
    public class SegmentService : ISegmentService
    {
        private readonly ISegmentTrackingStore _store;
        private readonly ISegmentKeyBuilder _builder;

        private string _cache;
        private bool _dirty = true;

        public SegmentService(ISegmentTrackingStore store, ISegmentKeyBuilder builder)
        {
            _store = store;
            _builder = builder;
            _store.Changed += OnStoreChanged;
        }

        public string Segment
        {
            get
            {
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
