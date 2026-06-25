using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class GlassRoomViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private const string GlassRoomViewPath = "Mechanics/GlassRoomView";

        private GameObject _glassRoomPrefab;
        private GlassRoomView _glassRoomInstance;

        private GlassRoomHolderModifier _modelModifier;
        private ISpawner _spawner;

        public void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner)
        {
            _spawner = spawner;

            _modelModifier = ownedModifier as GlassRoomHolderModifier;
            if (_modelModifier == null) return;

            _modelModifier.OnUnlocked += HandleUnlocked;
            _modelModifier.OnCompletionsChanged += HandleCompletionsChanged;

            _glassRoomPrefab = Resources.Load<GameObject>(GlassRoomViewPath);
            if (_glassRoomPrefab != null)
            {
                var go = _spawner.Spawn(_glassRoomPrefab, view.transform.position, view.transform);
                go.transform.localRotation = Quaternion.identity;
                _glassRoomInstance = go.GetComponent<GlassRoomView>();
                
                if (_glassRoomInstance != null)
                {
                    _glassRoomInstance.SetUp(_modelModifier.RemainingCompletions);

                    if (_modelModifier.IsUnlocked)
                    {
                        // Already unlocked at start, deactivate immediately
                        _glassRoomInstance.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void HandleCompletionsChanged(int remainingCompletions)
        {
            if (_glassRoomInstance != null)
            {
                _glassRoomInstance.UpdateCompletions(remainingCompletions);
            }
        }

        private void HandleUnlocked(bool immediate)
        {
            if (_glassRoomInstance == null) return;

            if (immediate)
            {
                _glassRoomInstance.gameObject.SetActive(false);
                if (_spawner != null)
                {
                    _spawner.Return(_glassRoomInstance.gameObject);
                }
                _glassRoomInstance = null;
            }
            else
            {
                // Play open animation and return to pool on complete
                _glassRoomInstance.Open(() =>
                {
                    if (_glassRoomInstance != null && _spawner != null)
                    {
                        _spawner.Return(_glassRoomInstance.gameObject);
                        _glassRoomInstance = null;
                    }
                });
            }
        }

        public void Unbind()
        {
            if (_modelModifier != null)
            {
                _modelModifier.OnUnlocked -= HandleUnlocked;
                _modelModifier.OnCompletionsChanged -= HandleCompletionsChanged;
                _modelModifier = null;
            }

            if (_glassRoomInstance != null)
            {
                if (_spawner != null)
                {
                    _spawner.Return(_glassRoomInstance.gameObject);
                }
                _glassRoomInstance = null;
            }
            _spawner = null;
        }
    }
}
