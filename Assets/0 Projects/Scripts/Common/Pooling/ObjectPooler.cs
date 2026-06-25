using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Common.Pooling
{
    public class ObjectPooler : MonoBehaviour, ISpawner
    {
        private class PrefabPool
        {
            private readonly GameObject _prefab;
            private readonly Transform _container;
            private readonly Queue<GameObject> _pool = new();

            public PrefabPool(GameObject prefab, Transform container)
            {
                _prefab = prefab;
                _container = container;
            }

            public GameObject Rent(Transform parent)
            {
                var obj = _pool.Count > 0 ? _pool.Dequeue() : Instantiate(_prefab, _container);
                obj.transform.SetParent(parent != null ? parent : _container);
                obj.SetActive(true);
                return obj;
            }

            public void Return(GameObject obj)
            {
                if (obj == null) return;
                obj.SetActive(false);
                if (_container != null)
                {
                    try
                    {
                        obj.transform.SetParent(_container);
                    }
                    catch (System.Exception)
                    {
                        // Handle the case where _container is in the process of being destroyed
                    }
                }

                _pool.Enqueue(obj);
            }
        }

        private readonly Dictionary<GameObject, PrefabPool> _prefabPools = new();
        private readonly Dictionary<GameObject, PrefabPool> _activeObjects = new();
        private bool _isDestroyed;

        private void OnDestroy()
        {
            _isDestroyed = true;
        }

        private PrefabPool GetOrCreatePool(GameObject prefab)
        {
            if (prefab == null) return null;
            if (!_prefabPools.TryGetValue(prefab, out var pool))
            {
                var container = new GameObject($"Pool_{prefab.name}");
                container.transform.SetParent(transform);
                pool = new PrefabPool(prefab, container.transform);
                _prefabPools.Add(prefab, pool);
            }

            return pool;
        }

        public GameObject Rent(GameObject prefab, Transform parent)
        {
            if (prefab == null) return null;
            var pool = GetOrCreatePool(prefab);
            var obj = pool.Rent(parent);
            _activeObjects[obj] = pool;
            return obj;
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Transform parent)
        {
            var obj = Rent(prefab, parent);
            if (obj != null)
            {
                obj.transform.position = position;
            }

            return obj;
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
        {
            var obj = Rent(prefab, parent);
            if (obj != null)
            {
                obj.transform.position = position;
                obj.transform.rotation = rotation;
            }

            return obj;
        }

        public void Return(GameObject obj)
        {
            if (obj == null) return;
            if (_isDestroyed) return;
            if (_activeObjects.Remove(obj, out var pool))
            {
                pool.Return(obj);
            }
            else
            {
                // Fallback: If not managed, warn and destroy
                Debug.LogWarning(
                    $"[ObjectPooler] Object '{obj.name}' was not rented from this pooler or has already been returned. Destroying instead.");
                Destroy(obj);
            }
        }
    }
}