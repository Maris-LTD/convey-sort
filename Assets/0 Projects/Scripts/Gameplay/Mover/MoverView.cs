using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class MoverView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private MoverDisplay display;
        public MoverMovement movement;

        private Mover _mover;
        public Mover Mover => _mover;
        private bool _canInteract;
        public MoverDisplay Display => display;
        
        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;

        private readonly List<IMoverViewModifier> _viewModifiers = new();
        private readonly List<Component> _componentBuffer = new();

        public void Bind(Mover mover, IGameplayRegistry registry)
        {
            _mover = mover;
            transform.localScale = Vector3.one;

            if (display != null)
            {
                display.enabled = true;
                display.gameObject.SetActive(true);
            }

            display.SetUp(mover);

            _mover.OnClickableChanged += SetInteract;

            if (registry != null)
            {
                registry.RegisterMover(mover, this);
                registry.RegisterMovement(movement);
            }

            movement.Initialize(mover);

            // Bind view modifiers using the Hybrid pattern
            foreach (var modelMod in mover.Modifiers)
            {
                AttachViewModifier(modelMod);
            }

            // Mechanic có thể được gắn thêm giữa màn (camo lột ra Hidden/Star), lúc đó vòng lặp trên
            // đã chạy xong từ lâu nên phải bắt qua event.
            _mover.OnModifierAdded += AttachViewModifier;

            int inHolderLayer = LayerMask.NameToLayer("InHolder");
            if (inHolderLayer != -1)
            {
                SetLayerRecursively(gameObject, inHolderLayer);
            }
        }

        private void AttachViewModifier(IMoverModifier modelMod)
        {
            if (modelMod == null || _mover == null) return;

            var viewModType = Modifiers.ViewModifierMapping.GetViewModifierType(modelMod.GetType());
            if (viewModType == null) return;

            var viewMod = FindExactComponent(viewModType);
            if (viewMod == null)
            {
                viewMod = gameObject.AddComponent(viewModType) as IMoverViewModifier;
            }
            else if (_viewModifiers.Contains(viewMod))
            {
                // Prefab đã mang sẵn component này và nó đã bind rồi — bind lại sẽ nhân đôi subscription.
                return;
            }

            if (viewMod == null) return;

            viewMod.Bind(this, _mover);
            _viewModifiers.Add(viewMod);
        }

        private IMoverViewModifier FindExactComponent(System.Type viewModType)
        {
            GetComponents(_componentBuffer);
            for (int i = 0; i < _componentBuffer.Count; i++)
            {
                if (_componentBuffer[i] != null && _componentBuffer[i].GetType() == viewModType)
                {
                    return _componentBuffer[i] as IMoverViewModifier;
                }
            }

            return null;
        }

        public void Unbind(IGameplayRegistry registry)
        {
            if (_mover != null) _mover.OnModifierAdded -= AttachViewModifier;

            foreach (var viewMod in _viewModifiers)
            {
                viewMod.Unbind();
            }
            _viewModifiers.Clear();

            if (_mover != null)
            {
                _mover.OnClickableChanged -= SetInteract;
                if (registry != null)
                {
                    registry.UnregisterMover(_mover);
                    registry.UnregisterMovement(movement);
                }
                _mover = null;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _eventBus.Publish(new MoverPointerDownEvent { Mover = _mover });

            if (!_canInteract)
                return;

            _mover.HandleMoverClicked();
        }

        private void SetInteract(bool canInteract)
        {
            _canInteract = canInteract;

            display.ChangeClickableVisual(canInteract);
        }

        private void OnDestroy()
        {
            if (_mover != null)
            {
                _mover.OnClickableChanged -= SetInteract;
                _mover.OnModifierAdded -= AttachViewModifier;
            }
        }

        public void OnPositionUpdated()
        {
            for (int i = 0; i < _viewModifiers.Count; i++)
            {
                if (_viewModifiers[i] is FrozenMoverViewModifier frozenMod)
                {
                    frozenMod.UpdateGroupView();
                }
            }
        }

        public void SetLayerRecursively(int newLayer)
        {
            if (newLayer == -1) return;
            SetLayerRecursively(gameObject, newLayer);
        }

        private void SetLayerRecursively(GameObject obj, int newLayer)
        {
            obj.layer = newLayer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, newLayer);
            }
        }
    }
}