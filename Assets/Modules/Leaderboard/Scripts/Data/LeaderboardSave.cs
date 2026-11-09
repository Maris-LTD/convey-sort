using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardSave
    {
        public const string ModuleId = "leaderboard";

        private static IModuleSaveStore Store => Eject.GetService<IModuleSaveStore>();

        private LeaderboardSaveData _data;

        private LeaderboardSaveData Data
        {
            get
            {
                if (_data == null)
                {
                    _data = Store != null ? Store.Load<LeaderboardSaveData>(ModuleId) : null;
                    _data ??= new LeaderboardSaveData();
                }
                return _data;
            }
        }

        public int Score
        {
            get => Data.score;
            set => Data.score = value;
        }

        public string CountryCode
        {
            get
            {
                if (string.IsNullOrEmpty(Data.countryCode))
                {
                    Data.countryCode = CountryHelper.GetCurrentCountry();
                    Save();
                }
                return Data.countryCode;
            }
            set
            {
                Data.countryCode = value;
                Save();
            }
        }

        public long SeasonId
        {
            get => Data.seasonId;
            set => Data.seasonId = value;
        }

        public long LastEndedSeasonId
        {
            get => Data.lastEndedSeasonId;
            set => Data.lastEndedSeasonId = value;
        }

        public int LastEndedScore
        {
            get => Data.lastEndedScore;
            set => Data.lastEndedScore = value;
        }

        public long LastCheckedSeasonId
        {
            get => Data.lastCheckedSeasonId;
            set => Data.lastCheckedSeasonId = value;
        }

        public int SeasonIndex
        {
            get => Data.seasonIndex;
            set => Data.seasonIndex = value;
        }

        public long MatchmakingSeasonId
        {
            get => Data.matchmakingSeasonId;
            set => Data.matchmakingSeasonId = value;
        }

        public void Save()
        {
            if (_data != null)
            {
                Store?.Save(ModuleId, _data);
            }
        }

        public void Clear()
        {
            _data = new LeaderboardSaveData();
            Store?.Clear(ModuleId);
        }
    }
}
