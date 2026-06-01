using UnityEngine;

namespace VCGame.Common.Pooling
{
    public interface ISpawner
    {
        public GameObject Rent(GameObject prefab, Transform parent);
        public GameObject Spawn(GameObject prefab, Vector3 position, Transform parent);
        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent);
        public void Return(GameObject obj);
    }
}