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
                moverView.transform.localPosition = oldWorldPos - slot.position;

                Tween moveTween = null;
                moveTween = moverView.transform.DOLocalMove(Vector3.zero, 0.5f)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                    {
                        _activeTweens.Remove(moveTween);
                        done++;
                        if (done == total)
                        {
                            onComplete?.Invoke();
                            _eventBus.Publish(new HolderReleaseCompletedEvent { Holder = holder });
                        }
                    });
                _activeTweens.Add(moveTween);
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
