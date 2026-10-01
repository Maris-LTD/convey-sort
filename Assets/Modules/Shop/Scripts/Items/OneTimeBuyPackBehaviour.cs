using System;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Shop
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV", sourceAssembly: "Assembly-CSharp")]
    public class OneTimeBuyPackBehaviour : IPackBehaviour
    {
        [SerializeField] private string productId;

        [Inject] private readonly IGamePurchaseHistory _history;

        public PackCategory Category => PackCategory.OneTime;

        public bool ValidateActiveSelf(bool validate)
        {
            bool valid = _history.HasPurchased(productId);
            return !valid;
        }
    }
}