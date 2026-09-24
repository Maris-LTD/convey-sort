using System;

namespace Games.Core.Services
{
    public interface IGameRemoteConfig
    {
        int Generation { get; }
        event Action Fetched;
        string GetString(string key, string defaultValue = "");
        int GetInt(string key, int defaultValue = 0);
        bool GetBool(string key, bool defaultValue = false);
    }
}
