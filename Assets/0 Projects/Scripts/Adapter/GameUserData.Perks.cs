using System;
using MNV;

namespace BallSort
{
    public partial class GameUserData
    {
        public bool HasGoldenProfile => UserData.HasGoldenProfile;

        public event Action OnProfileStyleChange
        {
            add => UserData.OnProfileStyleChange += value;
            remove => UserData.OnProfileStyleChange -= value;
        }

        public void SetGoldenProfile(DateTime endTime)
        {
            UserData.SetGoldenProfile(endTime);
        }

        public void SetMaxLifeBonus(int bonus, DateTime endTime)
        {
            UserData.SetMaxLifeBonus(bonus, endTime);
        }
    }
}
