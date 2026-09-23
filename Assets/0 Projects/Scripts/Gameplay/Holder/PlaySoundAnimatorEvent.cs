using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class PlaySoundAnimatorEvent : MonoBehaviour
    {
        [SerializeField] private SfxId soundId;

        [Inject] private readonly IGameAudio _audio;
        
        public void PlaySound()
        {
            _audio.Play(soundId);
        }
    }
}