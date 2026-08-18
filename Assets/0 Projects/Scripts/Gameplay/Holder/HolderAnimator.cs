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
        [SerializeField] private float popInDuration = 0.25f;
        [SerializeField] private float popInStagger = 0.05f;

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
        
        // Start-of-level pop: deepest slot first, each mover scaling up from zero.
        public void AnimatePopIn(IReadOnlyList<MoverView> views, float startDelay)
        {
            if (views == null) return;

            float delay = startDelay;
            for (int i = views.Count - 1; i >= 0; i--)
            {
                var moverView = views[i];
                if (moverView == null) continue;

                // Resting scale comes from MoverMovementData.inScale, so capture it instead of assuming one.
                Vector3 restScale = moverView.transform.localScale;
                moverView.transform.localScale = Vector3.zero;

                var tween = moverView.transform.DOScale(restScale, popInDuration)
                    .SetDelay(delay)
                    .SetEase(Ease.OutBack);
                tween.OnComplete(() => _activeTweens.Remove(tween));
                _activeTweens.Add(tween);

                delay += popInStagger;
            }
        }

        public void AnimateRemove(MoverView moverView, int index, IGameplayRegistry registry)
        {
            if (moverView == null) return;

            float delay = index * 0.08f + UnityEngine.Random.Range(0f, 0.05f);
            Vector3 targetPos = moverView.transform.position - Vector3.forward * 1.5f;

            var seq = DOTween.Sequence();
            _activeTweens.Add(seq);
            seq.SetDelay(delay);
            seq.OnUpdate(moverView.OnPositionUpdated);
            seq.Append(moverView.transform.DOMove(targetPos, 0.4f).SetEase(Ease.OutQuad));
            seq.Append(moverView.transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InBack));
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
            Action onComplete, bool sideStep = true)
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
                seq.OnUpdate(moverView.OnPositionUpdated);

                seq.Append(moverView.transform.DOLocalMoveZ(-liftHeight, durationLift).SetEase(Ease.OutQuad));

                if (sideStep && isGoingDown)
                {
                    seq.Append(moverView.transform.DOLocalMoveX(tempLocalX, durationX1).SetEase(Ease.InOutQuad));
                }
                else if (sideStep)
                {
                    // Keeps upward movers in sync with the ones taking the sideways detour.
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

        private Animator _originalAnimator;
        
        public void OverrideAnimator(Animator newAnimator)
        {
            _originalAnimator = animator;
            animator = newAnimator;
        }

        public void ResetAnimator()
        {
            if (_originalAnimator != null)
            {
                animator = _originalAnimator;
            }
        }
    }
}
