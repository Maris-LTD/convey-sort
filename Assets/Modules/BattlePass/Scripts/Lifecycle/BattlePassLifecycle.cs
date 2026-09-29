using System;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassLifecycle
    {
        private readonly SeasonCalendar _calendar;

        public BattlePassLifecycle(SeasonCalendar calendar)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
        }

        public SeasonCalendar Calendar => _calendar;

        public BattlePassState GetState(BattlePassSaveData save, BattlePassConfig config, int playerLevel)
        {
            if (IsEnded(save))
                return BattlePassState.Ended;

            if (IsActive(save))
                return BattlePassState.Active;

            if (IsClockRewound(save))
                return BattlePassState.Suspended;

            return playerLevel >= config.UnlockLevel ? BattlePassState.Eligible : BattlePassState.Locked;
        }

        public bool IsActive(BattlePassSaveData save) =>
            save.joined && _calendar.IsCurrent(save.seasonId) && !IsSettled(save);

        public bool IsEnded(BattlePassSaveData save) =>
            save.joined && _calendar.IsPast(save.seasonId) && !IsSettled(save);

        public bool TryJoin(BattlePassSaveData save, BattlePassConfig config, int playerLevel)
        {
            if (GetState(save, config, playerLevel) != BattlePassState.Eligible)
                return false;

            save.StartSeason(_calendar.CurrentId);
            KeyProgression.Reconcile(save, config);
            return true;
        }

        public bool TryAwardWin(BattlePassSaveData save, BattlePassConfig config, int difficulty,
            out KeyProgressResult result)
        {
            result = default;
            if (!IsActive(save))
                return false;

            int keys = config.KeysFor(difficulty);
            if (keys <= 0)
                return false;

            result = KeyProgression.AddKeys(save, config, keys);
            return true;
        }

        private static bool IsSettled(BattlePassSaveData save) => save.settledSeasonId == save.seasonId;

        private bool IsClockRewound(BattlePassSaveData save) =>
            (save.joined && IsNotBeforeCurrent(save.seasonId)) || IsNotBeforeCurrent(save.settledSeasonId);

        private bool IsNotBeforeCurrent(int seasonId) =>
            BattlePassSeason.IsValidId(seasonId) && seasonId >= _calendar.CurrentId;
    }
}
