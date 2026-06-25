using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LockHolderViewModifier : MonoBehaviour, IHolderViewModifier
    {
        private const string LockViewPath = "Mechanics/Lock";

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
                Transform parent = LockManager.Instance != null ? LockManager.Instance.transform : view.transform;
                var go = _spawner.Spawn(prefab, view.transform.position, view.transform.rotation, parent);
                _lockInstance = go.GetComponent<LockView>();
                if (_lockInstance != null)
                {
                    _lockInstance.SetUp(_colorId);
                    if (LockManager.Instance != null)
                    {
                        LockManager.Instance.RegisterLockView(_colorId, _lockInstance);
                    }

                    if (_modelModifier.IsUnlocked)
                    {
                        _lockInstance.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void HandleUnlocked()
        {
            if (LockManager.Instance != null)
            {
                LockManager.Instance.UnregisterLockView(_colorId);
            }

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

            if (LockManager.Instance != null)
            {
                LockManager.Instance.UnregisterLockView(_colorId);
            }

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