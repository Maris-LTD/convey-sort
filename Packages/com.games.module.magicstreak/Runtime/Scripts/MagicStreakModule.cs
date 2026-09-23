using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string ControllerPrefabPath = "MagicStreak/MagicStreakController";
        private const string HomeTopBarSlot = "home.top_bar";
        private const string HomePrefabPath = "MagicStreak/HomeMagicStreak";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IModuleUiRegistry _ui;

        private GameObject _controller;
        private GameObject _homePrefab;

        public string ModuleId => MagicStreakSave.ModuleId;

        public void Install()
        {
            _controller = Object.Instantiate(Resources.Load<GameObject>(ControllerPrefabPath));
            _homePrefab = Resources.Load<GameObject>(HomePrefabPath);
            _ui.Provide(HomeTopBarSlot, _homePrefab);
        }

        public void Uninstall()
        {
            _ui?.Withdraw(HomeTopBarSlot, _homePrefab);
            _homePrefab = null;

            if (_controller != null)
                Object.Destroy(_controller);

            _controller = null;
        }

        public object LoadSave() => _store.Load<MagicStreakSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (MagicStreakSaveData)data);
    }
}
