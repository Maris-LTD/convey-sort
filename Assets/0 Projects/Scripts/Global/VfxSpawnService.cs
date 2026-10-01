using Games.Core.Services;
using System.Collections;
using BallSort.Common.Pooling;
using Electron.Eject;
using Games.Core.Singletons;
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
            RestartAnimators(go);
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

        private static void RestartAnimators(GameObject go)
        {
            var animators = go.GetComponentsInChildren<Animator>(true);
            for (int i = 0; i < animators.Length; i++)
            {
                animators[i].Rebind();
                animators[i].Update(0f);
            }
        }

        private IEnumerator ReturnWhenFinished(GameObject go)
        {
            var systems = go.GetComponentsInChildren<ParticleSystem>(true);
            var animators = go.GetComponentsInChildren<Animator>(true);

            if (systems.Length == 0 && animators.Length == 0)
            {
                yield return null;
                if (go.activeSelf) _pooler.Return(go);
                yield break;
            }

            while (go.activeInHierarchy && (AnyParticleAlive(systems) || AnyAnimatorPlaying(animators)))
            {
                yield return null;
            }

            if (go.activeSelf) _pooler.Return(go);
        }

        private static bool AnyParticleAlive(ParticleSystem[] systems)
        {
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i].IsAlive(true)) return true;
            }

            return false;
        }

        private static bool AnyAnimatorPlaying(Animator[] animators)
        {
            for (int i = 0; i < animators.Length; i++)
            {
                var animator = animators[i];
                if (animator == null || !animator.gameObject.activeInHierarchy) continue;

                for (int layer = 0; layer < animator.layerCount; layer++)
                {
                    if (animator.IsInTransition(layer)) return true;

                    var state = animator.GetCurrentAnimatorStateInfo(layer);
                    if (state.loop) continue;
                    if (state.normalizedTime < 1f) return true;
                }
            }

            return false;
        }
    }
}
