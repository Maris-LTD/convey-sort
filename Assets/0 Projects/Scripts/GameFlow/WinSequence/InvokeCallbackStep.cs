using System;
using UnityEngine;
using UnityEngine.Events;

namespace BallSort.GameFlow
{
    public class InvokeCallbackStep : ABaseWinSequenceStep
    {
        [SerializeField] private UnityEvent callback;

        public override void Run(Action onComplete)
        {
            callback?.Invoke();
            onComplete?.Invoke();
        }

        public override void ResetStep()
        {
        }
    }
}
