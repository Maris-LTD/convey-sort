using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Feedback
{
    public class AudioService : MonoBehaviour, IGameAudio, IEjectable
    {
        [SerializeField] private AudioClip homeMusicClip;

        protected AudioManager Manager { get; private set; }

        protected virtual void Awake()
        {
            Manager = AudioManager.Instance;
        }

        public virtual void Register(IScope scope)
        {
            scope.Register<IGameAudio>(this);
        }

        public virtual void Unregister(IScope scope)
        {
            scope.Unregister<IGameAudio>();
        }

        public void Play(AudioClip clip)
        {
            Manager.PlayMusic(clip);
        }

        public void PlaySfx(int sfxId, float volume = 1f)
        {
            Manager.PlaySfx(sfxId, volume);
        }

        public void PlayHomeMusic()
        {
            Manager.PlayMusic(homeMusicClip);
        }

        public void StopMusic()
        {
            Manager.StopMusic();
        }
    }
}
