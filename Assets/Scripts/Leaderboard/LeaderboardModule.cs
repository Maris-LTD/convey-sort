using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;

namespace MNV
{
    public class LeaderboardModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;

        public string ModuleId => LeaderboardSave.ModuleId;

        public void Install()
        {
        }

        public void Uninstall()
        {
        }

        public object LoadSave() => _store.Load<LeaderboardSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (LeaderboardSaveData)data);
    }
}
