using System;

namespace Games.Core.Ui
{
    public interface ILoseOfferContent
    {
        event Action OnRevivePurchased;
        void OnShown();
    }
}
