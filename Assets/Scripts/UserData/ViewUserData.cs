using _0_Projects.Scripts.OutGame.DailyBonus;
using BallSort.Journey;
using BallSort.MagicStreak;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Singletons;
using Sirenix.OdinInspector;

namespace MNV
{
    public class ViewUserData : SingletonDontDestroy<ViewUserData>
    {
        [Inject] private readonly IModuleSaveStore _store;

        [ShowInInspector] private UserDataModel userData;
        [ShowInInspector, FoldoutGroup("Modules")] private MagicStreakSaveData magicStreak;
        [ShowInInspector, FoldoutGroup("Modules")] private JourneySaveData journey;
        [ShowInInspector, FoldoutGroup("Modules")] private LeaderboardSaveData leaderboard;
        [ShowInInspector, FoldoutGroup("Modules")] private DailyBonusSaveData dailyBonus;
        [ShowInInspector, FoldoutGroup("Modules")] private WelcomeBackSaveData welcomeBack;

        private void Start()
        {
            Refresh();
        }

        [Button]
        public void Refresh()
        {
            userData = UserData.Data;
            magicStreak = _store.Load<MagicStreakSaveData>(MagicStreakSave.ModuleId);
            journey = _store.Load<JourneySaveData>(JourneySave.ModuleId);
            leaderboard = _store.Load<LeaderboardSaveData>(LeaderboardSave.ModuleId);
            dailyBonus = _store.Load<DailyBonusSaveData>(DailyBonusService.ModuleId);
            welcomeBack = _store.Load<WelcomeBackSaveData>(WelcomeBackService.ModuleId);
        }

        [Button]
        public void SaveUserData()
        {
            UserData.Save();
            _store.Save(MagicStreakSave.ModuleId, magicStreak);
            _store.Save(JourneySave.ModuleId, journey);
            _store.Save(LeaderboardSave.ModuleId, leaderboard);
            _store.Save(DailyBonusService.ModuleId, dailyBonus);
            _store.Save(WelcomeBackService.ModuleId, welcomeBack);
        }
    }
}
