using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace VcGame.AnimationSequencer
{
    public class AnimationHelper : MonoBehaviour
    {
        [SerializeField] private List<DOTweenAnimation> tweenAnimations;
        [SerializeField] private UnityEvent onAnimationEnd;
        [SerializeField] private UnityEvent onAnimationStart;

        private Sequence _sequence;
        
        public void StartAnimation()
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            onAnimationStart?.Invoke();

            foreach (var tween in tweenAnimations)
            {
                if (tween == null)
                    continue;

                tween.CreateTween(true, false);

                if (tween.tween != null)
                    _sequence.Insert(tween.delay, tween.tween);
            }

            _sequence.OnComplete(() => onAnimationEnd?.Invoke());
        }
    }
}