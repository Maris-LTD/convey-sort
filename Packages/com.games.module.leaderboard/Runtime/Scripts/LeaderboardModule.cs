using System;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Modules;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;

        private IDisposable _levelCompletedSub;

        public string ModuleId => LeaderboardSave.ModuleId;

        public void Install()
        {
            _levelCompletedSub ??= GameEventBus.SubscribeAsDisposable<LevelCompletedEvent>(OnLevelCompleted);
        }

        public void Uninstall()
        {
            _levelCompletedSub?.Dispose();
            _levelCompletedSub = null;
        }

        public object LoadSave() => _store.Load<LeaderboardSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (LeaderboardSaveData)data);

        private static void OnLevelCompleted(LevelCompletedEvent evt)
        {
            LeaderboardScore.AddWin(evt.FirstTry);
        }
    }
}
