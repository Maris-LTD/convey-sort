using System;

namespace Games.Modules.Ads
{
    public interface IAdsEvents
    {
        event Action<AdEventInfo> Displayed;
        event Action<AdEventInfo> Clicked;
        event Action<AdEventInfo> Hidden;
        event Action<AdFormatKind, AdDisplayError> DisplayFailed;
        event Action<AdFormatKind> RewardEarned;
        event Action<AdEventInfo> RevenuePaid;
    }
}
