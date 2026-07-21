using System;
using BallSort.AnimationSequencer;
using UnityEngine;

namespace BallSort.GameFlow
{
    public class AnimationSequenceStep : ABaseWinSequenceStep
    {
        [SerializeField] private AnimationHelper animationHelper;


        public override void Run(Action onComplete)
        {
            animationHelper.gameObject.SetActive(true);
            animationHelper.StartAnimation();
            onComplete?.Invoke();
        }

        public override void ResetStep()
        {
            animationHelper.gameObject.SetActive(false);
        }
    }
}