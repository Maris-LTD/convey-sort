using BallSort.GameData;
using Electron.Eject;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    using UnityEngine;

    public interface ILevelMusic
    {
        void PlayLvMusic(LevelType levelType);
    }

    public static class GameAudioExtensions
    {
        public static void Play(this IGameAudio audio, SfxId sfxId, float volume = 1f)
        {
            audio.PlaySfx((int)sfxId, volume);
        }
    }

    public class GameAudio : MonoBehaviour, IGameAudio, ILevelMusic, IEjectable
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
            scope.Register<ILevelMusic>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameAudio>();
            scope.Unregister<ILevelMusic>();
        }

        public void Play(AudioClip clip)
        {
            _audioManager.PlayMusic(clip);
        }

        public void PlaySfx(int sfxId, float volume = 1f)
        {
            _audioManager.PlaySfx((SfxId)sfxId, volume);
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