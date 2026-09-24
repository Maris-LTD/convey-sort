using System;
using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Shop
{
    [Serializable]
    public class BattlePassPackBehaviour : IPackBehaviour
    {
        [Inject] private readonly IBattlePassOfferGate _gate;

        public PackCategory Category => PackCategory.Featured;

        public bool ValidateActiveSelf(bool validate)
        {
            return validate && _gate != null && _gate.CanOfferPremium;
        }
    }
}
