using System;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Shop
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV", sourceAssembly: "Assembly-CSharp")]
    public class RemoveAdsPackBehaviour : IPackBehaviour
    {
        private const string RemoveAdsKey = "remove_ads";

        [Inject] private readonly IGamePurchaseHistory _history;
        
        public bool ValidateActiveSelf(bool validate)
        {
            bool valid = _history.HasPurchasedMatching(RemoveAdsKey);
            return !valid;
        }
    }
}