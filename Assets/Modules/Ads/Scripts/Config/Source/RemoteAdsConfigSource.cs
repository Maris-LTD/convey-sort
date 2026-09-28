using Games.Core.Services;
using Games.Core.Utils;

namespace Games.Modules.Ads
{
    public class RemoteAdsConfigSource : IAdsConfigSource
    {
        private readonly IGameRemoteConfig _remoteConfig;
        private readonly string _configKey;
        private readonly string _defaultConfig;

        public RemoteAdsConfigSource(IGameRemoteConfig remoteConfig, string configKey, string defaultConfig)
        {
            _remoteConfig = remoteConfig;
            _configKey = configKey;
            _defaultConfig = defaultConfig;
        }

        public int Version => _remoteConfig.Generation;

        public string GetRawConfig()
        {
            return GzipStringHelper.Decompress(_defaultConfig);
            var config = _remoteConfig.GetString(_configKey);
            if (string.IsNullOrEmpty(config))
                config = _defaultConfig;

            return GzipStringHelper.Decompress(config);
        }
    }
}
