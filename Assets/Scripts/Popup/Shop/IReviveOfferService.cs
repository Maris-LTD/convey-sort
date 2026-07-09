using System;

namespace MNV
{
    public interface IReviveOfferService
    {
        bool IsOfferActive { get; }
        float RemainingSeconds { get; }

        event Action OnChanged;

        void OnLosePresented(int level);
        void ConsumeOnPurchase();
        void Expire();
    }
}
