using BallSort.Global;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HolderAnimationEvent : MonoBehaviour
    {
        [SerializeField] private GameObject textFx;
        [SerializeField] private Vector3 offset;
        [SerializeField] private ParticleSystem impactFx;
 
        [Inject] private readonly IVfxSpawnService fxSpawnService;
        [Inject] private readonly IGameAudio _gameAudio;
        
        public void ShowTextFx()
        {
            fxSpawnService.Play(textFx, this.transform.position + offset);
        }

        public void PlayPunchAudio()
        {
            _gameAudio.Play(SfxId.Add2);
        }

        public void PlayAudio()
        {
            _gameAudio.Play(SfxId.ParkCompleted);
        }

        public void ShowImpactFx()
        {
            impactFx.Play();
        }
    }
}