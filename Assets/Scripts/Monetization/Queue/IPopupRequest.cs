using System;

namespace MNV.Monetization
{
    public interface IPopupRequest
    {
        int Priority { get; }
        void Show(Action onClosed);
    }
}
