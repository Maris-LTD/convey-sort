using System;

namespace Games.Modules.GameFlow
{
    public interface ILoseOfferContent
    {
        event Action OnRevivePurchased;
        void OnShown();
    }
}
