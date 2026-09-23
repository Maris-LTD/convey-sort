using Games.Core.Utils;
using MNV;

namespace BallSort
{
    public class RemoteAdsConfigSource : IAdsConfigSource
    {
        private const string AdsConfigKey = "CONFIG_IAA";

        private const string DefaultConfig =
            "H4sIAAAAAAAA/43OwQnAMAwDwIVckFxCQ5fJIhq+TvVo84vBEgd++D4o6IKYtR3KhkHMYWy23rKCpJNOOkcpEk7N4zgXJf+qTwKf2qK0Hpe6MKG7AAAA";

        public int Version => RemoteConfigManager.Generation;

        public string GetRawConfig()
        {
            var config = RemoteConfigManager.GetString(AdsConfigKey);
            if (string.IsNullOrEmpty(config))
                config = DefaultConfig;

            return GzipStringHelper.Decompress(config);
        }
    }
}
