using System;

namespace Games.Modules.BattlePass
{
    public interface IBattlePassPerkTarget
    {
        void SetMaxLifeBonus(int bonus, DateTime endTime);
        void SetGoldenProfile(DateTime endTime);
    }
}
