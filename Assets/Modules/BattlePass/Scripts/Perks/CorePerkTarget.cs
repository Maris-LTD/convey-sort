using System;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class CorePerkTarget : IBattlePassPerkTarget
    {
        private readonly IGameLiveData _live;
        private readonly IGameUserData _user;

        public CorePerkTarget(IGameLiveData live, IGameUserData user)
        {
            _live = live;
            _user = user;
        }

        public void SetMaxLifeBonus(int bonus, DateTime endTime) => _live?.SetMaxLifeBonus(bonus, endTime);

        public void SetGoldenProfile(DateTime endTime) => _user?.SetGoldenProfile(endTime);
    }
}
