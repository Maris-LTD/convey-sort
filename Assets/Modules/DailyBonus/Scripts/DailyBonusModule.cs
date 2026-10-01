using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.DailyBonus
{
    public class DailyBonusModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string HomeModulesSlot = "home.modules";
        private const string HomePrefabPath = "DailyBonus/HomeDailyBonus";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IModuleUiRegistry _ui;

        private GameObject _homePrefab;

        public string ModuleId => DailyBonusService.ModuleId;

        public void Install()
        {
            _homePrefab = Resources.Load<GameObject>(HomePrefabPath);
            _ui.Provide(HomeModulesSlot, _homePrefab);
        }

        public void Uninstall()
        {
            _ui?.Withdraw(HomeModulesSlot, _homePrefab);
            _homePrefab = null;
        }

        public object LoadSave() => _store.Load<DailyBonusSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (DailyBonusSaveData)data);
    }
}
