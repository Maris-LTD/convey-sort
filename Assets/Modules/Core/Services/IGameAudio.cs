using UnityEngine;

namespace Games.Core.Services
{
    public interface IGameAudio
    {
        void Play(AudioClip clip);
        void PlaySfx(int sfxId, float volume = 1f);
        void PlayHomeMusic();
        void StopMusic();
    }
}
