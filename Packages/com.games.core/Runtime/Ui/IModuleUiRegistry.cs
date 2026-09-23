using UnityEngine;

namespace Games.Core.Ui
{
    public interface IModuleUiRegistry
    {
        GameObject Mount(string slotId, GameObject prefab);
    }
}
