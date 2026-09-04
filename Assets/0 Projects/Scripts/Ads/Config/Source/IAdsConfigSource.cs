namespace BallSort
{
    public interface IAdsConfigSource
    {
        string GetRawConfig();

        int Version => 0;
    }
}
