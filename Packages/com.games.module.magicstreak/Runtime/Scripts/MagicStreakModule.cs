using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;

        public string ModuleId => MagicStreakSave.ModuleId;

        public void Install()
        {
        }

        public void Uninstall()
        {
        }

        public object LoadSave() => _store.Load<MagicStreakSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (MagicStreakSaveData)data);
    }
}
