using System;
using System.Collections.Generic;
using UnityEngine;

namespace BallSort.GameFlow
{
    public class WinPlayVfxStep : ABaseWinSequenceStep
    {
        [SerializeField] private List<ParticleSystem> vfxPrefab;

        public override void Run(Action onComplete)
        {
            if (vfxPrefab == null)
            {
                Debug.LogWarning("[WinPlayVfxStep] VFX Prefab is not assigned.");
                onComplete?.Invoke();
                return;
            }

            vfxPrefab.ForEach(x => x.Play());
            onComplete?.Invoke();
        }
    }
}
