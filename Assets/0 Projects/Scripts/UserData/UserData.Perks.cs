using System;
using UnityEngine;

namespace MNV
{
    public static partial class UserData
    {
        public static event Action OnProfileStyleChange;

        public static int MaxLife => BASE_MAX_LIFE + ActiveMaxLifeBonus;

        private static int ActiveMaxLifeBonus =>
            _data != null && _data.maxLifeBonus > 0 && _data.maxLifeBonusEndTimeTicks > DateTime.UtcNow.Ticks
                ? _data.maxLifeBonus
                : 0;

        public static bool HasGoldenProfile => Data.goldenProfileEndTimeTicks > DateTime.UtcNow.Ticks;

        public static void SetMaxLifeBonus(int bonus, DateTime endTime)
        {
            RefreshLife();

            Data.maxLifeBonus = Mathf.Max(0, bonus);
            Data.maxLifeBonusEndTimeTicks = Data.maxLifeBonus > 0 ? endTime.ToUniversalTime().Ticks : 0;

            if (Data.life < MaxLife && Data.nextLifeRecoverTimeTicks <= 0)
                Data.nextLifeRecoverTimeTicks = DateTime.UtcNow.AddMinutes(LIFE_RECOVER_MINUTES).Ticks;

            Save();
            RefreshLife();
            OnLifeChange?.Invoke();
        }

        public static void SetGoldenProfile(DateTime endTime)
        {
            Data.goldenProfileEndTimeTicks = endTime.ToUniversalTime().Ticks;
            Save();
            OnProfileStyleChange?.Invoke();
        }
    }
}
