using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using BallSort.Utils;

namespace BallSort.Gameplay
{
    public class HolderAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        public Transform AnimatorRoot => animator != null ? animator.transform : transform;

        [SerializeField] private float popInDuration = 0.25f;
        [SerializeField] private float popInStagger = 0.05f;
        
        [SerializeField] private float sideStepClearance = 0.7f;

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;

        private const float RowEpsilon = 0.05f;

        private readonly int _completed = Animator.StringToHash("Completed");
        private readonly List<Tween> _activeTweens = new();
        private readonly List<Mover> _chainBuffer = new();
        private readonly List<RepositionPlan> _plans = new();

        private struct RepositionPlan
        {
            public Vector3 startLocal;
            public bool detour;
            public float detourLocalX;
        }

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
            
            bool hasChain = sideStep && HasChainedMover(moves);

            BuildPlans(moves, sideStep, hasChain);

            int done = 0;
            for (int i = 0; i < total; i++)
            {
                var (moverView, slot) = moves[i];
                var plan = _plans[i];

                moverView.transform.SetParent(slot);
                moverView.transform.rotation = Quaternion.Euler(0, 0, 0);
                moverView.transform.SetAsFirstSibling();
                moverView.transform.localPosition = plan.startLocal;

                bool detour = plan.detour;
                float tempLocalX = plan.detourLocalX;

                float liftHeight = 0.6f;
                float durationLift = 0.15f;
                float durationX1 = 0.15f;
                float durationY = 0.2f;
                float durationX2 = 0.15f;
                float durationDrop = 0.15f;

                var seq = DOTween.Sequence();
                seq.OnUpdate(moverView.OnPositionUpdated);

                seq.Append(moverView.transform.DOLocalMoveZ(-liftHeight, durationLift).SetEase(Ease.OutQuad));

                if (detour)
                {
                    seq.Append(moverView.transform.DOLocalMoveX(tempLocalX, durationX1).SetEase(Ease.InOutQuad));
                }
                else if (sideStep)
                {
                    // Keeps straight-moving movers (upward ones, and chained blocks) in sync with the detour.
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

       
        private void BuildPlans(IReadOnlyList<(MoverView view, Transform slot)> moves, bool sideStep, bool hasChain)
        {
            _plans.Clear();


            var reference = moves[0].slot;
            float minX = float.MaxValue;
            float maxX = float.MinValue;

            for (int i = 0; i < moves.Count; i++)
            {
                float x = reference.InverseTransformPoint(moves[i].slot.position).x;
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
            }

            float center = (minX + maxX) * 0.5f;

            for (int i = 0; i < moves.Count; i++)
            {
                var (view, slot) = moves[i];

                Vector3 startLocal = slot.InverseTransformPoint(view.transform.position);
                bool goingDown = startLocal.y > RowEpsilon;
                bool changesRow = Mathf.Abs(startLocal.y) > RowEpsilon;
                bool chained = hasChain && ChainedRelease.TryGetLiveBlock(view.Mover, _chainBuffer);


                float slotX = reference.InverseTransformPoint(slot.position).x;
                float dir = slotX >= center ? 1f : -1f;
                float lane = (dir > 0f ? maxX : minX) + dir * sideStepClearance;

                _plans.Add(new RepositionPlan
                {
                    startLocal = startLocal,
                    detour = sideStep && !chained && (goingDown || (hasChain && changesRow)),
                    detourLocalX = startLocal.x + (lane - slotX)
                });
            }

            UnifyLongPairs(moves);
        }


        private void UnifyLongPairs(IReadOnlyList<(MoverView view, Transform slot)> moves)
        {
            for (int i = 0; i < moves.Count; i++)
            {
                var view = moves[i].view;
                var mod = LongMoverReception.GetModifier(view != null ? view.Mover : null);
                if (mod is not { IsLeader: true } || mod.Group == null) continue;

                int follower = IndexOfMover(moves, mod.Group.Follower);
                if (follower < 0) continue;

                var plan = _plans[follower];
                if (plan.detour == _plans[i].detour) continue;

                plan.detour = _plans[i].detour;
                _plans[follower] = plan;
            }
        }

        private static int IndexOfMover(IReadOnlyList<(MoverView view, Transform slot)> moves, Mover mover)
        {
            if (mover == null) return -1;

            for (int i = 0; i < moves.Count; i++)
            {
                var view = moves[i].view;
                if (view != null && view.Mover == mover) return i;
            }

            return -1;
        }

        private bool HasChainedMover(IReadOnlyList<(MoverView view, Transform slot)> moves)
        {
            for (int i = 0; i < moves.Count; i++)
            {
                var view = moves[i].view;
                if (view != null && ChainedRelease.TryGetLiveBlock(view.Mover, _chainBuffer)) return true;
            }

            return false;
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
            if (_originalAnimator == null) _originalAnimator = animator;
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