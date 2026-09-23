using UnityEngine;

namespace BallSort.Global
{
    public interface IVfxSpawnService
    {
        GameObject Play(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null);
        GameObject Play(GameObject prefab, Vector3 position, Transform parent = null);
    }
}
