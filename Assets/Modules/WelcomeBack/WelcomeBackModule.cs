using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.WelcomeBack
{
    public class WelcomeBackModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleUiRegistry _ui;
        [Inject] private readonly IModuleSaveStore _store;

        private readonly WelcomeBackStep _step = new();

        public string ModuleId => WelcomeBackService.ModuleId;

        public void Install()
        {
            _ui.RegisterHomeEntryStep(WelcomeBackIds.HomeEntrySlot, _step);
        }

        public void Uninstall()
        {
            _ui?.UnregisterHomeEntryStep(WelcomeBackIds.HomeEntrySlot, _step);
        }

        public object LoadSave() => _store.Load<WelcomeBackSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (WelcomeBackSaveData)data);
    }
}
