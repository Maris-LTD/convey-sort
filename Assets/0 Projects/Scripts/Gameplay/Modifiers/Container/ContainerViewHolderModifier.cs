using System.Linq;
using UnityEngine;
using VCGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public class ContainerViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private const string ContainerViewPath = "Mechanics/ContainerView";

        private GameObject _containerPrefab;
        private ContainerView _containerInstance;

        private ContainerHolderModifier _modelModifier;
        private ISpawner _spawner;

        public void Bind(HolderView view, Holder holder, ISpawner spawner)
        {
            _spawner = spawner;

            _modelModifier = holder.Modifiers.OfType<ContainerHolderModifier>().FirstOrDefault();
            if (_modelModifier == null) return;

            _modelModifier.OnUnlocked += HandleUnlocked;

            _containerPrefab = Resources.Load<GameObject>(ContainerViewPath);
            if (_containerPrefab != null)
            {
                var go = _spawner.Spawn(_containerPrefab, view.transform.position, view.transform);
                go.transform.localRotation = Quaternion.identity;
                _containerInstance = go.GetComponent<ContainerView>();
                
                if (_containerInstance != null)
                {
                    _containerInstance.SetUp(_modelModifier.RequiredColor);

                    if (_modelModifier.IsUnlocked)
                    {
                        // Already unlocked at start, deactivate immediately
                        _containerInstance.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void HandleUnlocked(bool immediate)
        {
            if (_containerInstance == null) return;

            if (immediate)
            {
                _containerInstance.gameObject.SetActive(false);
                if (_spawner != null)
                {
                    _spawner.Return(_containerInstance.gameObject);
                }
                _containerInstance = null;
            }
            else
            {
                // Play open animation and return to pool on complete
                _containerInstance.Open(() =>
                {
                    if (_containerInstance != null && _spawner != null)
                    {
                        _spawner.Return(_containerInstance.gameObject);
                        _containerInstance = null;
                    }
                });
            }
        }

        public void Unbind()
        {
            if (_modelModifier != null)
            {
                _modelModifier.OnUnlocked -= HandleUnlocked;
                _modelModifier = null;
            }

            if (_containerInstance != null)
            {
                if (_spawner != null)
                {
                    _spawner.Return(_containerInstance.gameObject);
                }
                _containerInstance = null;
            }
            _spawner = null;
        }
    }
}