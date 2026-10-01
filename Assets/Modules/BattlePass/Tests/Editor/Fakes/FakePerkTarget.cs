using System;

namespace Games.Modules.BattlePass.Tests
{
    public sealed class FakePerkTarget : IBattlePassPerkTarget
    {
        public int LifeBonus { get; private set; }
        public DateTime LifeBonusEnd { get; private set; }
        public DateTime GoldenEnd { get; private set; }
        public int Calls { get; private set; }

        public void SetMaxLifeBonus(int bonus, DateTime endTime)
        {
            LifeBonus = bonus;
            LifeBonusEnd = endTime;
            Calls++;
        }

        public void SetGoldenProfile(DateTime endTime)
        {
            GoldenEnd = endTime;
            Calls++;
        }

        public bool HasLifeBonusAt(DateTime now) => LifeBonus > 0 && LifeBonusEnd > now;

        public bool HasGoldenAt(DateTime now) => GoldenEnd > now;
    }
}
