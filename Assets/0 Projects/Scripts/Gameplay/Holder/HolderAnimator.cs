using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;
using BallSort.Utils;

namespace BallSort.Gameplay
{
    public class HolderAnimator : MonoBehaviour
    {
        
        [SerializeField] private Animator animator;
        
        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;

        private readonly int _completed = Animator.StringToHash("Completed");
        private readonly List<Tween> _activeTweens = new();

        public void PlayIdle()
        {
            if (animator == null) return;
            animator.ResetTrigger(_completed);
        }

        public void PlayCompletedAnimation()
        {
            if (animator == null) return;
            animator.SetTrigger(_completed);
        }
        
        public void AnimateRemove(MoverView moverView, int index, IGameplayRegistry registry)
        {
            if (moverView == null) return;

            Vector3 collectionPivot = Vector3.zero;
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                collectionPivot = mainCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 10f));
                collectionPivot.z = moverView.transform.position.z;
            }

            Vector3 offset = new Vector3(
                UnityEngine.Random.Range(-0.4f, 0.4f),
                UnityEngine.Random.Range(-0.4f, 0.4f),
                0f);
            Vector3 endValue = collectionPivot + offset;

            float delay = index * 0.08f + UnityEngine.Random.Range(0f, 0.05f);

            var seq = DOTween.Sequence();
            _activeTweens.Add(seq);
            seq.SetDelay(delay);
            seq.Append(moverView.transform.DOJumpCustom(endValue, -Vector3.forward, 3f, 1, 0.8f));
            seq.OnComplete(() =>
            {
                _activeTweens.Remove(seq);
                moverView.Unbind(registry);
                if (_spawner != null)
                {
                    _spawner.Return(moverView.gameObject);
                }
            });
        }

        public void AnimateReposition(IReadOnlyList<(MoverView view, Transform slot)> moves, Holder holder,
            Action onComplete)
        {
            int total = moves.Count;
            if (total == 0)
            {
                onComplete?.Invoke();
                return;
            }

            int done = 0;
            foreach (var (moverView, slot) in moves)
            {
                Vector3 oldWorldPos = moverView.transform.position;

                moverView.transform.SetParent(slot);
                moverView.transform.rotation = Quaternion.Euler(0, 0, 0);
                moverView.transform.SetAsFirstSibling();

                Vector3 startLocalPos = slot.InverseTransformPoint(oldWorldPos);
                moverView.transform.localPosition = startLocalPos;

                bool isGoingDown = startLocalPos.y > 0.05f;
                float offsetDir = startLocalPos.x >= 0f ? 1f : -1f;
                float tempLocalX = startLocalPos.x + offsetDir * 1.0f;

                float liftHeight = 0.6f;
                float durationLift = 0.15f;
                float durationX1 = 0.15f;
                float durationY = 0.2f;
                float durationX2 = 0.15f;
                float durationDrop = 0.15f;

                var seq = DOTween.Sequence();

                seq.Append(moverView.transform.DOLocalMoveZ(-liftHeight, durationLift).SetEase(Ease.OutQuad));

                if (isGoingDown)
                {
                    seq.Append(moverView.transform.DOLocalMoveX(tempLocalX, durationX1).SetEase(Ease.InOutQuad));
                }
                else
                {
                    seq.AppendInterval(durationX1);
                }

                seq.Append(moverView.transform.DOLocalMoveY(0f, durationY).SetEase(Ease.InOutQuad));

                seq.Append(moverView.transform.DOLocalMoveX(0f, durationX2).SetEase(Ease.InOutQuad));

                seq.Append(moverView.transform.DOLocalMoveZ(0f, durationDrop).SetEase(Ease.InQuad));

                seq.OnComplete(() =>
                {
                    _activeTweens.Remove(seq);
                    done++;
                    if (done == total)
                    {
                        onComplete?.Invoke();
                        _eventBus.Publish(new HolderReleaseCompletedEvent { Holder = holder });
                    }
                });

                _activeTweens.Add(seq);
            }
        }

        public void KillAll()
        {
            foreach (var tween in _activeTweens)
            {
                tween?.Kill();
            }
            _activeTweens.Clear();
        }

        private void OnDestroy()
        {
            KillAll();
        }
    }
}
