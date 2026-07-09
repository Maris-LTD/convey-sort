using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace BallSort.AnimationSequencer
{
    public class AnimationHelper : MonoBehaviour
    {
        [SerializeField] private List<DOTweenAnimation> tweenAnimations;
        [SerializeField] private UnityEvent onAnimationEnd;
        [SerializeField] private UnityEvent onAnimationStart;

        private Sequence _sequence;
        
        [Button]
        public void StartAnimation(float delay = 0f)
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
                    _sequence.Insert(tween.delay + delay, tween.tween);
            }

            _sequence.OnComplete(() => onAnimationEnd?.Invoke());
        }
    }
}