using Electron.Eject;
using MNV;

namespace BallSort
{
    using UnityEngine;
    
    public interface IGameAudio
    {
        void Play(AudioClip clip);
        void Play(SfxId sfxId, float volume);
    }

    public class GameGameAudio : MonoBehaviour, IGameAudio, IEjectable
    {
        public void Register(IScope scope)
        {
            scope.Register<IGameAudio>(this);    
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameAudio>();
        }

        public void Play(AudioClip clip)
        {
            AudioManager.Instance.PlayMusic(clip);
        }

        public void Play(SfxId sfxId, float volume)
        {
            AudioManager.Instance.PlaySfx(sfxId, volume);
        }
    }
}