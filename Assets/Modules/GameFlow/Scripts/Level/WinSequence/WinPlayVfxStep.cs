using System;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using Electron.Eject;

namespace Games.Modules.GameFlow
{
    public class WinPlayVfxStep : ABaseWinSequenceStep
    {
        [SerializeField] private bool playAudio;
        [SerializeField, SfxId] private int fireworkSfx = 23;
        [SerializeField] private List<ParticleSystem> vfxPrefab;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _gameHaptic;
        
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
                _gameAudio.PlaySfx(fireworkSfx);
                _gameHaptic.Play(HapticType.Success);
            }
            
            vfxPrefab.ForEach(x =>
            {
                x.gameObject.SetActive(true);
            });
            onComplete?.Invoke();
        }

        public override void ResetStep()
        {
            vfxPrefab.ForEach(x => { x.gameObject.SetActive(false); });
        }
    }
}