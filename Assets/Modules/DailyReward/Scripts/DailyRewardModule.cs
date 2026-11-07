using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;

namespace Games.Modules.DailyReward
{
    public class DailyRewardModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;

        public string ModuleId => DailyRewardIds.ModuleId;

        public void Install()
        {
        }

        public void Uninstall()
        {
        }

        public object LoadSave() => _store.Load<DailyRewardSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (DailyRewardSaveData)data);
    }
}
