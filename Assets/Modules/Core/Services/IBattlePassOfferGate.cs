using System;

namespace Games.Core.Services
{
    public interface IBattlePassOfferGate
    {
        bool CanOfferPremium { get; }
        event Action Changed;
    }
}
