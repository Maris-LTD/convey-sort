namespace Games.Core.Modules
{
    public interface IModuleSaveOwner
    {
        string ModuleId { get; }
        object LoadSave();
        void WriteSave(object data);
    }
}
