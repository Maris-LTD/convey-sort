using BallSort.Common.Pooling;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class ScrewMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private const string ScrewViewPath = "Mechanics/ScrewView";
        [Inject] private readonly ISpawner _spawner;

        private MoverView _view;
        private GameObject _screwInstance;

        public void Bind(MoverView view, Mover model)
        {
            _view = view;

            var prefab = Resources.Load<GameObject>(ScrewViewPath);
            if (prefab == null || _spawner == null) return;

            _screwInstance = _spawner.Spawn(prefab, _view.transform.position, _view.transform.rotation, _view.transform);
            if (_screwInstance == null) return;

            var screwTransform = _screwInstance.transform;
            screwTransform.localPosition = Vector3.zero;
            screwTransform.localRotation = Quaternion.identity;
            screwTransform.localScale = Vector3.one;
        }

        public void Unbind()
        {
            if (_screwInstance != null)
            {
                if (_spawner != null) _spawner.Return(_screwInstance);
                _screwInstance = null;
            }

            _view = null;
        }
    }
}
