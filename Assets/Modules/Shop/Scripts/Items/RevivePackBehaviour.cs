using System;
using Electron.Eject;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Shop
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV", sourceAssembly: "Assembly-CSharp")]
    public class RevivePackBehaviour : IPackBehaviour
    {
        [Inject] private readonly IReviveOfferService _offerService;

        public PackCategory Category => PackCategory.Revive;

        public bool ValidateActiveSelf(bool validate) =>_offerService?.IsOfferActive ?? false;
    }
}
