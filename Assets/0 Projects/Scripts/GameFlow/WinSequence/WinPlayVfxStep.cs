using System;
using UnityEngine;

namespace BallSort.GameFlow
{
    public class WinPlayVfxStep : ABaseWinSequenceStep
    {
        [SerializeField] private ParticleSystem vfxPrefab;

        public override void Run(Action onComplete)
        {
            if (vfxPrefab == null)
            {
                Debug.LogWarning("[WinPlayVfxStep] VFX Prefab is not assigned.");
                onComplete?.Invoke();
                return;
            }

            vfxPrefab.Play();
            onComplete?.Invoke();
        }
    }
}
