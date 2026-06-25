using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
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
        private ISpawner _spawner;
        public MoverDisplay Display => display;

        private readonly List<IMoverViewModifier> _viewModifiers = new();
        private readonly List<Component> _dynamicComponents = new();

        public void Bind(Mover mover, IBoardService boardService, IHolderService holderService, IGameplayRegistry registry, ISpawner spawner)
        {
            _mover = mover;
            transform.localScale = Vector3.one;
            
            _spawner = spawner;

            display.SetUp(mover);

            _mover.OnClickableChanged += SetInteract;

            if (registry != null)
            {
                registry.RegisterMover(mover, this);
                registry.RegisterMovement(movement);
            }

            movement.Initialize(mover, boardService, holderService);

            // Bind view modifiers using the Hybrid pattern
            foreach (var modelMod in mover.Modifiers)
            {
                var viewModType = Modifiers.ViewModifierMapping.GetViewModifierType(modelMod.GetType());
                if (viewModType == null) continue;

                var viewMod = GetComponent(viewModType) as IMoverViewModifier;
                if (viewMod == null)
                {
                    var comp = gameObject.AddComponent(viewModType);
                    _dynamicComponents.Add(comp);
                    viewMod = comp as IMoverViewModifier;
                }

                if (viewMod != null)
                {
                    viewMod.Bind(this, mover, this._spawner);
                    _viewModifiers.Add(viewMod);
                }
            }

            int inHolderLayer = LayerMask.NameToLayer("InHolder");
            if (inHolderLayer != -1)
            {
                SetLayerRecursively(gameObject, inHolderLayer);
            }
        }

        public void Unbind(IGameplayRegistry registry)
        {
            foreach (var viewMod in _viewModifiers)
            {
                viewMod.Unbind();
            }
            _viewModifiers.Clear();

            foreach (var comp in _dynamicComponents)
            {
                if (comp != null)
                {
                    Destroy(comp);
                }
            }
            _dynamicComponents.Clear();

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
            GameplayEventBus.Publish(new MoverPointerDownEvent { Mover = _mover });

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