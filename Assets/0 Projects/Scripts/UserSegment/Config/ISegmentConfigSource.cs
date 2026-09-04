namespace BallSort.UserSegment
{
    public interface ISegmentConfigSource
    {
        string GetRawConfig();

        int Version => 0;
    }
}
