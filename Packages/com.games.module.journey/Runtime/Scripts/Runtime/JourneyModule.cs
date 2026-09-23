using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Journey
{
    public class JourneyModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string ControllerPrefabPath = "Journey/JourneyController";

        [Inject] private readonly IModuleSaveStore _store;

        private GameObject _controller;

        public string ModuleId => JourneySave.ModuleId;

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

        public object LoadSave() => _store.Load<JourneySaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (JourneySaveData)data);
    }
}
