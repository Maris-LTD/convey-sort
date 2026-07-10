using System;
using Electron.Eject;

namespace MNV
{
    [Serializable]
    public class RevivePackBehaviour : IPackBehaviour
    {
        [Inject] private readonly IReviveOfferService _offerService;

        public PackCategory Category => PackCategory.Revive;

        public bool ValidateActiveSelf(bool validate) =>_offerService?.IsOfferActive ?? false;
    }
}
