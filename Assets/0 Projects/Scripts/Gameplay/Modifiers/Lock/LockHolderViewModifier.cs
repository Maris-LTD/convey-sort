using BallSort.Common.Pooling;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LockHolderViewModifier : MonoBehaviour, IHolderViewModifier
    {
        private const string LockViewPath = "Mechanics/Lock";

        [Inject] private readonly ILockManager _lockManager;

        private LockHolderModifier _modelModifier;
        private ISpawner _spawner;
        private LockView _lockInstance;
        private int _colorId;

        public void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner)
        {
            _spawner = spawner;
            _modelModifier = ownedModifier as LockHolderModifier;
            if (_modelModifier == null) return;

            _colorId = _modelModifier.LockColorId;
            _modelModifier.OnUnlocked += HandleUnlocked;

            var prefab = Resources.Load<GameObject>(LockViewPath);
            if (prefab != null && _spawner != null)
            {
                var go = _spawner.Spawn(prefab, view.transform.position, view.transform.rotation, view.transform);
                _lockInstance = go.GetComponent<LockView>();
                if (_lockInstance != null)
                {
                    _lockInstance.SetUp(_colorId);
                    _lockManager?.RegisterLockView(_colorId, _lockInstance);

                    if (_modelModifier.IsUnlocked)
                    {
                        _lockInstance.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void HandleUnlocked()
        {
            _lockManager?.UnregisterLockView(_colorId);

            if (_lockInstance != null)
            {
                if (_spawner != null)
                {
                    _spawner.Return(_lockInstance.gameObject);
                }
                _lockInstance = null;
            }
        }

        public void Unbind()
        {
            if (_modelModifier != null)
            {
                _modelModifier.OnUnlocked -= HandleUnlocked;
                _modelModifier = null;
            }

            _lockManager?.UnregisterLockView(_colorId);

            if (_lockInstance != null)
            {
                if (_spawner != null)
                {
                    _spawner.Return(_lockInstance.gameObject);
                }
                _lockInstance = null;
            }
            _spawner = null;
        }
    }
}