using System.Collections;
using BallSort.Common.Pooling;
using BallSort.Common.Singleton;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Global
{
    public class VfxSpawnService : PersistentMonoBehaviourSingleton<VfxSpawnService>, IVfxSpawnService
    {
        private ObjectPooler _pooler;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;

            _pooler = GetComponent<ObjectPooler>();
            if (_pooler == null) _pooler = gameObject.AddComponent<ObjectPooler>();

            EjectService<IVfxSpawnService>.Register(this);
        }

        public GameObject Play(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null || _pooler == null) return null;

            var go = _pooler.Spawn(prefab, position, rotation, parent);
            if (go == null) return null;

            RestartParticles(go);
            StartCoroutine(ReturnWhenFinished(go));
            return go;
        }

        public GameObject Play(GameObject prefab, Vector3 position, Transform parent = null)
        {
            return Play(prefab, position, Quaternion.identity, parent);
        }

        private static void RestartParticles(GameObject go)
        {
            var systems = go.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Clear(true);
                systems[i].Play(true);
            }
        }

        private IEnumerator ReturnWhenFinished(GameObject go)
        {
            var systems = go.GetComponentsInChildren<ParticleSystem>(true);

            if (systems.Length == 0)
            {
                yield return null;
                if (go.activeSelf) _pooler.Return(go);
                yield break;
            }

            bool anyAlive = true;
            while (anyAlive && go.activeInHierarchy)
            {
                anyAlive = false;
                for (int i = 0; i < systems.Length; i++)
                {
                    if (systems[i].IsAlive(true))
                    {
                        anyAlive = true;
                        break;
                    }
                }
                yield return null;
            }

            if (go.activeSelf) _pooler.Return(go);
        }
    }
}
