using System.Collections.Generic;
using UnityEngine;

namespace Games.Core.Services
{
    public class PrefsModuleSaveStore : IModuleSaveStore
    {
        private const string KeyPrefix = "module.";

        private readonly Dictionary<string, object> _cache = new();
        private readonly Dictionary<string, string> _lastWrittenJson = new();

        public static string KeyOf(string moduleId) => KeyPrefix + moduleId;

        public T Load<T>(string moduleId) where T : class, new()
        {
            if (_cache.TryGetValue(moduleId, out var cached))
                return (T)cached;

            string json = PlayerPrefs.GetString(KeyOf(moduleId), string.Empty);
            T data = null;
            if (!string.IsNullOrEmpty(json))
            {
                data = JsonUtility.FromJson<T>(json);
                _lastWrittenJson[moduleId] = json;
            }

            data ??= new T();
            _cache[moduleId] = data;
            return data;
        }

        public void Save<T>(string moduleId, T data) where T : class
        {
            _cache[moduleId] = data;

            string json = JsonUtility.ToJson(data);
            if (_lastWrittenJson.TryGetValue(moduleId, out var last) && last == json)
                return;

            PlayerPrefs.SetString(KeyOf(moduleId), json);
            PlayerPrefs.Save();
            _lastWrittenJson[moduleId] = json;
        }

        public bool Has(string moduleId) => PlayerPrefs.HasKey(KeyOf(moduleId));

        public void Clear(string moduleId)
        {
            _cache.Remove(moduleId);
            _lastWrittenJson.Remove(moduleId);
            PlayerPrefs.DeleteKey(KeyOf(moduleId));
            PlayerPrefs.Save();
        }
    }
}
