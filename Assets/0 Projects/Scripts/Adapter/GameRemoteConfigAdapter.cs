using System;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class GameRemoteConfigAdapter : IGameRemoteConfig
    {
        public int Generation => RemoteConfigManager.Generation;

        public event Action Fetched
        {
            add => RemoteConfigManager.OnFetchSuccess += value;
            remove => RemoteConfigManager.OnFetchSuccess -= value;
        }

        public string GetString(string key, string defaultValue = "")
        {
            return RemoteConfigManager.GetString(key, defaultValue);
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            return RemoteConfigManager.GetInt(key, defaultValue);
        }

        public bool GetBool(string key, bool defaultValue = false)
        {
            return RemoteConfigManager.GetBool(key, defaultValue);
        }
    }
}
