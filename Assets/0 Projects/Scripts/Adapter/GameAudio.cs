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

    public class GameAudio : MonoBehaviour, IGameAudio, IEjectable
    {
        private AudioManager _audioManager;

        private void Awake()
        {
            _audioManager = AudioManager.Instance;
        }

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
            _audioManager.PlayMusic(clip);
        }

        public void Play(SfxId sfxId, float volume)
        {
            _audioManager.PlaySfx(sfxId, volume);
        }
    }
}