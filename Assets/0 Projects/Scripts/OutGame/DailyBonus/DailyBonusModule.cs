using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;

namespace BallSort.OutGame
{
    public class DailyBonusModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;

        public string ModuleId => _0_Projects.Scripts.OutGame.DailyBonus.DailyBonusService.ModuleId;

        public void Install()
        {
        }

        public void Uninstall()
        {
        }

        public object LoadSave() => _store.Load<DailyBonusSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (DailyBonusSaveData)data);
    }
}
