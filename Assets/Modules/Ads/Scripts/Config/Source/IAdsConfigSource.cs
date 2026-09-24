namespace Games.Modules.Ads
{
    public interface IAdsConfigSource
    {
        string GetRawConfig();

        int Version => 0;
    }
}
