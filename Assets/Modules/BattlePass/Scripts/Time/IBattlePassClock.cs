using System;

namespace Games.Modules.BattlePass
{
    public interface IBattlePassClock
    {
        DateTime Now { get; }
    }
}
