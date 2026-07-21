using BallSort.GameData;
using Electron.Eject;
using MNV;

namespace BallSort
{
    using UnityEngine;

    public interface IGameAudio
    {
        void Play(AudioClip clip);
        void Play(SfxId sfxId, float volume = 1);
        void PlayHomeMusic();
        void PlayLvMusic(LevelType levelType);
        void StopMusic();
    }

    public class GameAudio : MonoBehaviour, IGameAudio, IEjectable
    {
        private AudioManager _audioManager;

        [SerializeField] private AudioClip homeMusicClip;
        [SerializeField] private AudioClip lvMusicClip;
        [SerializeField] private AudioClip lvHardMusicClip;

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

        public void Play(SfxId sfxId, float volume = 1f)
        {
            _audioManager.PlaySfx(sfxId, volume);
        }

        public void PlayHomeMusic()
        {
            _audioManager.PlayMusic(homeMusicClip);
        }

        public void PlayLvMusic(LevelType levelType)
        {
            _audioManager.PlayMusic(levelType == LevelType.Normal ? lvMusicClip : lvHardMusicClip);
        }

        public void StopMusic()
        {
            _audioManager.StopMusic();
        }
    }
}