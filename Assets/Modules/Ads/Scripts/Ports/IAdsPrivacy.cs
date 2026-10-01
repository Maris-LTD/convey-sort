using System;

namespace Games.Modules.Ads
{
    public interface IAdsPrivacy
    {
        bool IsGeographyKnown { get; }
        bool CanShowConsent { get; }
        void ShowConsent(Action onCompleted);
    }
}
