using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class StarViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private const string StarViewPath = "Mechanics/Star";
        private GameObject _starPrefab;
        private StarView _starInstance;

        private ISpawner _spawner;
        private HolderView _view;

        public void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner)
        {
            _view = view;
            _spawner = spawner;

            _starPrefab = Resources.Load(StarViewPath) as GameObject;

            if (_spawner != null && _starPrefab != null)
            {
                _starInstance = _spawner.Rent(_starPrefab, view.transform).GetComponent<StarView>();
                _starInstance.transform.localPosition = Vector3.zero;
                _starInstance.transform.localRotation = Quaternion.identity;

                if (_starInstance.Slots != null && _starInstance.Slots.Count > 0)
                {
                    _view.OverrideSlots(_starInstance.Slots);
                }
            }

            _view.HolderRenderers.ForEach(x => x.enabled = false);
        }

        public void Unbind()
        {
            if (_spawner != null && _starInstance != null)
            {
                _spawner.Return(_starInstance.gameObject);
            }

            _starPrefab = null;
            _starInstance = null;
            _spawner = null;

            _view.HolderRenderers.ForEach(x => x.enabled = true);
            _view = null;
        }
    }
}
