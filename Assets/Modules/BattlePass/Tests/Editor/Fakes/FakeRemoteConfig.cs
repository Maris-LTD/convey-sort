using System;
using System.Collections.Generic;
using Games.Core.Services;

namespace Games.Modules.BattlePass.Tests
{
    public sealed class FakeRemoteConfig : IGameRemoteConfig
    {
        private readonly Dictionary<string, string> _strings = new();
        private readonly Dictionary<string, int> _ints = new();

        public int Generation { get; set; }
        public int StringReads { get; private set; }

        public event Action Fetched
        {
            add { }
            remove { }
        }

        public void SetString(string key, string value) => _strings[key] = value;

        public void SetInt(string key, int value) => _ints[key] = value;

        public string GetString(string key, string defaultValue = "")
        {
            StringReads++;
            return _strings.TryGetValue(key, out string value) ? value : defaultValue;
        }

        public int GetInt(string key, int defaultValue = 0) =>
            _ints.TryGetValue(key, out int value) ? value : defaultValue;

        public bool GetBool(string key, bool defaultValue = false) => defaultValue;
    }
}
