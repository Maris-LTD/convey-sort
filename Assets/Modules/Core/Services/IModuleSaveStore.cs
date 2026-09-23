namespace Games.Core.Services
{
    public interface IModuleSaveStore
    {
        T Load<T>(string moduleId) where T : class, new();
        void Save<T>(string moduleId, T data) where T : class;
        bool Has(string moduleId);
        void Clear(string moduleId);
    }
}
