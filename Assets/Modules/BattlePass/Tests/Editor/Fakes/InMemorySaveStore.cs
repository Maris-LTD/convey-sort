using System.Collections.Generic;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.BattlePass.Tests
{
    public sealed class InMemorySaveStore : IModuleSaveStore
    {
        private readonly Dictionary<string, string> _json = new();

        public int SaveCount { get; private set; }

        public string RawJson(string moduleId) => _json.TryGetValue(moduleId, out string json) ? json : null;

        public void SetRawJson(string moduleId, string json) => _json[moduleId] = json;

        public T Load<T>(string moduleId) where T : class, new()
        {
            if (!_json.TryGetValue(moduleId, out string json) || string.IsNullOrEmpty(json))
                return new T();

            return JsonUtility.FromJson<T>(json) ?? new T();
        }

        public void Save<T>(string moduleId, T data) where T : class
        {
            _json[moduleId] = JsonUtility.ToJson(data);
            SaveCount++;
        }

        public bool Has(string moduleId) => _json.ContainsKey(moduleId);

        public void Clear(string moduleId) => _json.Remove(moduleId);
    }
}
