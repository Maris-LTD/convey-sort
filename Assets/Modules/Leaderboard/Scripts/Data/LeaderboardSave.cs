using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardSave
    {
        public const string ModuleId = "leaderboard";

        private static IModuleSaveStore Store => Eject.GetService<IModuleSaveStore>();

        private LeaderboardSaveData Data => Store.Load<LeaderboardSaveData>(ModuleId);

        public int Score { get => Data.score; set => Data.score = value; }
        public long SeasonId { get => Data.seasonId; set => Data.seasonId = value; }
        public long LastEndedSeasonId { get => Data.lastEndedSeasonId; set => Data.lastEndedSeasonId = value; }
        public int LastEndedScore { get => Data.lastEndedScore; set => Data.lastEndedScore = value; }
        public long LastCheckedSeasonId { get => Data.lastCheckedSeasonId; set => Data.lastCheckedSeasonId = value; }
        public int SeasonIndex { get => Data.seasonIndex; set => Data.seasonIndex = value; }
        public long MatchmakingSeasonId { get => Data.matchmakingSeasonId; set => Data.matchmakingSeasonId = value; }

        public void Save() => Store.Save(ModuleId, Data);
        public void Clear() => Store.Clear(ModuleId);
    }
}
