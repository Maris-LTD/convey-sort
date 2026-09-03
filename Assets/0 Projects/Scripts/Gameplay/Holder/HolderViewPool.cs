using BallSort.Adapter;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Global;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HolderViewPool : MonoBehaviour
    {
        [SerializeField] private HolderView holderPrefab;
        [SerializeField] private HolderView continueHolderPrefab;
        [SerializeField] private LightView lightViewPrefab;

        [Inject] private readonly ISpawner _spawner;

        private LightView _lightViewInstance;

        public HolderView GetView(bool isContinue = false)
        {
            var prefab = (isContinue && continueHolderPrefab != null) ? continueHolderPrefab : holderPrefab;

            if (_spawner != null)
            {
                var go = _spawner.Spawn(prefab.gameObject, transform.position, transform.rotation, transform);
                return go.GetComponent<HolderView>();
            }

            return Instantiate(prefab, transform);
        }

        public void ReturnView(HolderView view)
        {
            if (view == null) return;

            view.UnbindAndReturnToPool();
            if (_spawner != null)
            {
                _spawner.Return(view.gameObject);
            }
        }

        public void SpawnLight(LevelData levelData)
        {
            ReturnLight();

            if (!TestSession.IsPlayTest && !GameConfigAdapter.IsWorldLightViewEnabled) return;
            if (lightViewPrefab == null || levelData.lightData == null) return;

            var pos = new Vector3(levelData.lightData.position.x, levelData.lightData.position.y,
                levelData.lightData.position.z);

            if (_spawner != null)
            {
                var go = _spawner.Spawn(lightViewPrefab.gameObject, pos, Quaternion.identity, transform);
                _lightViewInstance = go.GetComponent<LightView>();
            }
            else
            {
                _lightViewInstance = Instantiate(lightViewPrefab, pos, Quaternion.identity, transform);
            }

            if (_lightViewInstance != null)
            {
                _lightViewInstance.transform.localScale = Vector3.one * levelData.lightData.GetScale();
            }
        }

        public void ReturnLight()
        {
            if (_lightViewInstance == null) return;

            if (_spawner != null)
            {
                _spawner.Return(_lightViewInstance.gameObject);
            }
            else
            {
                Destroy(_lightViewInstance.gameObject);
            }

            _lightViewInstance = null;
        }
    }
}
