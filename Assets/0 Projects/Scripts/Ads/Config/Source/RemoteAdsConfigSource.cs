using MNV;

namespace BallSort
{
    public class RemoteAdsConfigSource : IAdsConfigSource
    {
        private const string AdsConfigKey = "CONFIG_IAA";

        private const string DefaultConfig =
            "H4sIAAAAAAAA/42O0QmAQAxDF6qQVA/FZW6RDG97VeingaQ8mo/cGwWdED18QT4wWbKfV0gZK8lKVr6tGWSeH9uVXfOjQxgfxIwGo4MveABwSXPotQAAAA==";

        public string GetRawConfig()
        {
            var config = RemoteConfigManager.GetString(AdsConfigKey);
            if (string.IsNullOrEmpty(config))
                config = DefaultConfig;

            return GzipStringHelper.Decompress(config);
        }
    }
}
