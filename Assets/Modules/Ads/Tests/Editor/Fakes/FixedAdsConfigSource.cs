namespace Games.Modules.Ads.Tests
{
    public sealed class FixedAdsConfigSource : IAdsConfigSource
    {
        private readonly string _raw;

        public FixedAdsConfigSource(string raw)
        {
            _raw = raw;
        }

        public string GetRawConfig() => _raw;
    }
}
