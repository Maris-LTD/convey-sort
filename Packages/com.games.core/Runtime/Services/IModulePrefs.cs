namespace Games.Core.Services
{
    public interface IModulePrefs
    {
        int GetInt(string moduleId, string key, int fallback = 0);
        void SetInt(string moduleId, string key, int value);
        string GetString(string moduleId, string key, string fallback = null);
        void SetString(string moduleId, string key, string value);
        bool Has(string moduleId, string key);
        void Delete(string moduleId, string key);
        void Flush();
    }
}
