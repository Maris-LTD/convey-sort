using UnityEngine;
using UnityEngine.EventSystems;

namespace VcGame.Gameplay
{
    public class MoverView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private MoverDisplay display;

        private Mover _mover;
        private bool _canInteract;

        public void Bind(Mover mover)
        {
            _mover = mover;

            display.SetUp(mover.Data);

            _mover.OnClickableChanged += SetInteract;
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