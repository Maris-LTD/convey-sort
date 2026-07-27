using Electron.Eject;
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