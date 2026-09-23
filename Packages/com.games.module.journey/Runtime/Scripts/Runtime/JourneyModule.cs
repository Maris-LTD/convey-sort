using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Journey
{
    public class JourneyModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string ControllerPrefabPath = "Journey/JourneyController";
        private const string HomeBackgroundSlot = "home.background";
        private const string HomeBackgroundPath = "Journey/HomeJourneyBackground";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IModuleUiRegistry _ui;

        private readonly JourneyRewardStep _rewardStep = new();

        private GameObject _controller;
        private GameObject _homeBackground;

        public string ModuleId => JourneySave.ModuleId;

        public void Install()
        {
            _controller = Object.Instantiate(Resources.Load<GameObject>(ControllerPrefabPath));
            _ui.RegisterHomeEntryStep(JourneyIds.HomeEntrySlot, _rewardStep);
            _homeBackground = Resources.Load<GameObject>(HomeBackgroundPath);
            _ui.Provide(HomeBackgroundSlot, _homeBackground);
        }

        public void Uninstall()
        {
            _ui?.UnregisterHomeEntryStep(JourneyIds.HomeEntrySlot, _rewardStep);
            _ui?.Withdraw(HomeBackgroundSlot, _homeBackground);
            _homeBackground = null;

            if (_controller != null)
                Object.Destroy(_controller);

            _controller = null;
        }

        public object LoadSave() => _store.Load<JourneySaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (JourneySaveData)data);
    }
}
