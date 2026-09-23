using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string ControllerPrefabPath = "MagicStreak/MagicStreakController";

        [Inject] private readonly IModuleSaveStore _store;

        private GameObject _controller;

        public string ModuleId => MagicStreakSave.ModuleId;

        public void Install()
        {
            _controller = Object.Instantiate(Resources.Load<GameObject>(ControllerPrefabPath));
        }

        public void Uninstall()
        {
            if (_controller != null)
                Object.Destroy(_controller);

            _controller = null;
        }

        public object LoadSave() => _store.Load<MagicStreakSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (MagicStreakSaveData)data);
    }
}
