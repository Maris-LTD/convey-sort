using System;

namespace Games.Modules.Monetization
{
    public interface IPopupRequest
    {
        int Priority { get; }
        void Show(Action onClosed);
    }
}
