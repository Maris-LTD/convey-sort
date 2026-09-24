using System;

namespace Games.Modules.BattlePass.Tests
{
    public sealed class FakeClock : IBattlePassClock
    {
        public DateTime Now { get; set; }

        public FakeClock(DateTime now)
        {
            Now = now;
        }

        public void Advance(TimeSpan delta) => Now += delta;
    }
}
