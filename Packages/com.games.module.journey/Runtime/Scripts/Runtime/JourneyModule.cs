using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;

namespace Games.Modules.Journey
{
    public class JourneyModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;

        public string ModuleId => JourneySave.ModuleId;

        public void Install()
        {
        }

        public void Uninstall()
        {
        }

        public object LoadSave() => _store.Load<JourneySaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (JourneySaveData)data);
    }
}
