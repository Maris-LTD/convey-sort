using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakSave
    {
        public const string ModuleId = "magicstreak";

        [Inject] private readonly IModuleSaveStore _store;

        private MagicStreakSaveData Data => _store.Load<MagicStreakSaveData>(ModuleId);

        public int Count { get => Data.count; set => Data.count = value; }
        public int Progress { get => Data.progress; set => Data.progress = value; }
        public int ClaimedMilestones { get => Data.claimedMilestones; set => Data.claimedMilestones = value; }
        public long EventStartTimeTicks { get => Data.eventStartTimeTicks; set => Data.eventStartTimeTicks = value; }
        public bool EventCompleted { get => Data.eventCompleted; set => Data.eventCompleted = value; }
        public int ActivationWeek { get => Data.activationWeek; set => Data.activationWeek = value; }
        public bool IntroScrolled { get => Data.introScrolled; set => Data.introScrolled = value; }
        public int ShownStreak { get => Data.shownStreak; set => Data.shownStreak = value; }

        public void Save() => _store.Save(ModuleId, Data);
    }
}
