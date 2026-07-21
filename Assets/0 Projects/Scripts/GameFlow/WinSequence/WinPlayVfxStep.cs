using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using MNV;
using Electron.Eject;

namespace BallSort.GameFlow
{
    public class WinPlayVfxStep : ABaseWinSequenceStep
    {
        [SerializeField] private bool playAudio;
        [SerializeField] private List<ParticleSystem> vfxPrefab;
        [Inject] private readonly IGameAudio _gameAudio;

        public override void Run(Action onComplete)
        {
            if (vfxPrefab == null)
            {
                Debug.LogWarning("[WinPlayVfxStep] VFX Prefab is not assigned.");
                onComplete?.Invoke();
                return;
            }

            if (playAudio)
            {
                _gameAudio.Play(SfxId.Win);
            }

            vfxPrefab.ForEach(x =>
            {
                x.gameObject.SetActive(true);
                x.Stop();
                x.Play();
            });
            onComplete?.Invoke();
        }

        public override void ResetStep()
        {
            vfxPrefab.ForEach(x => { x.gameObject.SetActive(false); });
        }
    }
}