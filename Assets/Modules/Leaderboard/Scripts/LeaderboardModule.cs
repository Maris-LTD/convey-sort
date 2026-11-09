using System;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string PagesSlot = "outgame.pages";
        private const string PagePath = "Leaderboard/LeaderboardPageSlot";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IModuleUiRegistry _ui;

        private IDisposable _levelCompletedSub;
        private GameObject _page;

        public string ModuleId => LeaderboardSave.ModuleId;

        public void Install()
        {
            _levelCompletedSub ??= GameEventBus.SubscribeAsDisposable<LevelCompletedEvent>(OnLevelCompleted);
            _page = Resources.Load<GameObject>(PagePath);
            _ui?.Provide(PagesSlot, _page);
        }

        public void Uninstall()
        {
            _levelCompletedSub?.Dispose();
            _levelCompletedSub = null;
            _ui?.Withdraw(PagesSlot, _page);
            _page = null;
        }

        public object LoadSave() => _store?.Load<LeaderboardSaveData>(ModuleId);

        public void WriteSave(object data) => _store?.Save(ModuleId, (LeaderboardSaveData)data);

        private static void OnLevelCompleted(LevelCompletedEvent evt)
        {
            LeaderboardScore.SetScore(evt.Level);
        }
    }
}
