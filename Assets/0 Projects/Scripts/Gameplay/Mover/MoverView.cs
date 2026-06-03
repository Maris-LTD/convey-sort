using UnityEngine;
using UnityEngine.EventSystems;
using VcGame.Gameplay.Board;

namespace VcGame.Gameplay
{
    public class MoverView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private MoverDisplay display;
        public MoverMovement movement;

        private Mover _mover;
        public Mover Mover => _mover;
        private bool _canInteract;

        public void Bind(Mover mover, IBoardService boardService, IHolderService holderService, IGameplayRegistry registry)
        {
            _mover = mover;

            display.SetUp(mover.Data);

            _mover.OnClickableChanged += SetInteract;

            if (registry != null)
            {
                registry.RegisterMover(mover, this);
                registry.RegisterMovement(movement);
            }

            movement.Initialize(mover, boardService, holderService);
        }

        public void Unbind(IGameplayRegistry registry)
        {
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
    }
}