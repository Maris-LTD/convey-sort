using System;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassPerks
    {
        public const int MaxLifeBonus = 3;

        private readonly BattlePassLifecycle _lifecycle;
        private readonly IBattlePassPerkTarget _target;

        public BattlePassPerks(BattlePassLifecycle lifecycle, IBattlePassPerkTarget target)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
            _target = target ?? throw new ArgumentNullException(nameof(target));
        }

        public bool ShouldHavePerks(BattlePassSaveData save) => save.premium && _lifecycle.IsActive(save);

        public bool Sync(BattlePassSaveData save, bool refresh = false)
        {
            if (ShouldHavePerks(save))
                return Grant(save, refresh);

            if (save.perksSeasonId == BattlePassSeason.None)
                return false;

            Revoke();
            save.perksSeasonId = BattlePassSeason.None;
            return true;
        }

        private bool Grant(BattlePassSaveData save, bool refresh)
        {
            bool alreadyGranted = save.perksSeasonId == save.seasonId;
            if (alreadyGranted && !refresh)
                return false;

            if (!_lifecycle.Calendar.TryGetSeason(save.seasonId, out BattlePassSeason season))
                return false;

            _target.SetMaxLifeBonus(MaxLifeBonus, season.EndExclusive);
            _target.SetGoldenProfile(season.EndExclusive);
            save.perksSeasonId = save.seasonId;
            return !alreadyGranted;
        }

        private void Revoke()
        {
            DateTime now = _lifecycle.Calendar.Now;
            _target.SetMaxLifeBonus(0, now);
            _target.SetGoldenProfile(now);
        }
    }
}
