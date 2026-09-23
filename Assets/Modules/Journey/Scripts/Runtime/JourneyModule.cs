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
        private const string PagesSlot = "outgame.pages";
        private const string PagePath = "Journey/JourneyPageSlot";
        private const string TabBadgeSlot = "outgame.notifications";
        private const string TabBadgePath = "Journey/JourneyTabBadge";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IModuleUiRegistry _ui;

        private readonly JourneyRewardStep _rewardStep = new();

        private GameObject _controller;
        private GameObject _homeBackground;
        private GameObject _page;
        private GameObject _tabBadge;

        public string ModuleId => JourneySave.ModuleId;

        public void Install()
        {
            _controller = Object.Instantiate(Resources.Load<GameObject>(ControllerPrefabPath));
            _ui.RegisterHomeEntryStep(JourneyIds.HomeEntrySlot, _rewardStep);
            _homeBackground = Resources.Load<GameObject>(HomeBackgroundPath);
            _ui.Provide(HomeBackgroundSlot, _homeBackground);
            _page = Resources.Load<GameObject>(PagePath);
            _ui.Provide(PagesSlot, _page);
            _tabBadge = Resources.Load<GameObject>(TabBadgePath);
            _ui.Provide(TabBadgeSlot, _tabBadge);
        }

        public void Uninstall()
        {
            _ui?.UnregisterHomeEntryStep(JourneyIds.HomeEntrySlot, _rewardStep);
            _ui?.Withdraw(HomeBackgroundSlot, _homeBackground);
            _ui?.Withdraw(PagesSlot, _page);
            _ui?.Withdraw(TabBadgeSlot, _tabBadge);
            _homeBackground = null;
            _page = null;
            _tabBadge = null;

            if (_controller != null)
                Object.Destroy(_controller);

            _controller = null;
        }

        public object LoadSave() => _store.Load<JourneySaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (JourneySaveData)data);
    }
}
