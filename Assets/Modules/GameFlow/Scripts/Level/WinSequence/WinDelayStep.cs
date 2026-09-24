using System;
using System.Collections;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class WinDelayStep : ABaseWinSequenceStep
    {
        [SerializeField] private float duration = 1.0f;

        public override void Run(Action onComplete)
        {
            StartCoroutine(DelayCoroutine(onComplete));
        }

        public override void ResetStep()
        {
        }

        private IEnumerator DelayCoroutine(Action onComplete)
        {
            yield return new WaitForSeconds(duration);
            onComplete?.Invoke();
        }
    }
}
