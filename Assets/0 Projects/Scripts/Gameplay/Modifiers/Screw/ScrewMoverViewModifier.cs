using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class ScrewMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private const string ScrewViewPath = "Mechanics/ScrewView";

        private MoverView _view;
        private ISpawner _spawner;
        private GameObject _screwInstance;

        public void Bind(MoverView view, Mover model, ISpawner spawner)
        {
            _view = view;
            _spawner = spawner;

            var prefab = Resources.Load<GameObject>(ScrewViewPath);
            if (prefab == null || _spawner == null) return;

            _screwInstance = _spawner.Spawn(prefab, _view.transform.position, _view.transform.rotation, _view.transform);
        }

        public void Unbind()
        {
            if (_screwInstance != null)
            {
                if (_spawner != null) _spawner.Return(_screwInstance);
                _screwInstance = null;
            }

            _view = null;
            _spawner = null;
        }
    }
}
