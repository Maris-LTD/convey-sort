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

        public void Bind(Mover mover)
        {
            _mover = mover;

            display.SetUp(mover.Data);

            _mover.OnClickableChanged += SetInteract;

            movement.MovementContext.mover = mover;
            movement.MovementContext.boardController = FindAnyObjectByType<BoardController>();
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
    }
}