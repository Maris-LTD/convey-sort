using System;

namespace Games.Modules.BattlePass
{
    public sealed class DeviceBattlePassClock : IBattlePassClock
    {
        public DateTime Now => DateTime.Now;
    }
}
