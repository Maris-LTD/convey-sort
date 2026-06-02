using DG.Tweening;
using UnityEngine;

namespace VcGame.Gameplay
{
    public class MoverContainer : MonoBehaviour
    {
        [SerializeField] private HolderView holderView;
        [SerializeField] private MoverMovementData movementData;

        public void ReleaseMover(int index, MoverView moverView, float delay = 0f)
        {
            var seq = DOTween.Sequence();
            
            if (index > 1)
            {
                seq.Append(TweenMoverForward(index, moverView));
            }

            if (delay > 0f)
            {
                seq.AppendInterval(delay);
            }

            seq.Append(TweenMoverOutOfHolder(moverView));
            seq.OnComplete(() => { moverView.movement.StartMoving(); });
        }

        public void ReceiveMover(int index, MoverView moverView)
        {
            var seq = DOTween.Sequence();
            seq.Append(TweenMoverToHolder(index, moverView));
            if (index > 1)
            {
                seq.Append(TweenMoverBackward(index, moverView));
            }

            seq.OnComplete(() => { moverView.movement.StopMoving(); });
        }

        private Tween TweenMoverToHolder(int toIndex, MoverView moverView)
        {
            //TODO: Use bezier path to this. 
            int targetIndex = 0;

            if (toIndex % 2 != 0)
            {
                targetIndex = 1;
            }

            var targetPosition = holderView.GetSlot(targetIndex).position;

            float duration = movementData != null ? movementData.toHolderDuration : 0.2f;
            return moverView.transform.DOMove(targetPosition, duration).SetEase(Ease.Linear);
        }

        private Tween TweenMoverOutOfHolder(MoverView moverView)
        {
            //TODO: Use bezier path to this.
            var targetPosition = holderView.transform.position;
            float duration = movementData != null ? movementData.outOfHolderDuration : 0.3f;
            return moverView.transform.DOMove(targetPosition, duration).SetEase(Ease.Linear);
        }

        private Tween TweenMoverForward(int fromIndex, MoverView moverView)
        {
            int targetIndex = 0;

            if (fromIndex % 2 != 0)
            {
                targetIndex = 1;
            }

            var targetPosition = holderView.GetSlot(targetIndex).position;

            //TODO: manage duration of this
            float duration = movementData != null ? movementData.forwardDuration : 0.3f;
            return moverView.transform.DOMove(targetPosition, duration).SetEase(Ease.Linear);
        }

        private Tween TweenMoverBackward(int toIndex, MoverView moverView)
        {
            var targetPosition = holderView.GetSlot(toIndex).position;

            //TODO: manage duration of this
            float duration = movementData != null ? movementData.backwardDuration : 0.3f;
            return moverView.transform.DOMove(targetPosition, duration).SetEase(Ease.Linear);
        }

        #region Testing

        [SerializeField] private int testIndex;
        [SerializeField] private MoverView testMoverView;
         
        [ContextMenu("Release Mover")]
        public void Release()
        {
            ReleaseMover(testIndex, testMoverView);
        }

        [ContextMenu("Receive Mover Backward")]
        public void ReceiveMover()
        {
            ReceiveMover(testIndex, testMoverView);
        }

        #endregion
    }
}