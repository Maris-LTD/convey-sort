using System;

namespace BallSort.UserSegment
{
    public interface ISegmentTrackingStore
    {
        SegmentTrackingData Data { get; }
        event Action Changed;
        void Load();
        void MarkChanged();
    }
}
