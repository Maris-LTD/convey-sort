using BallSort.GameData;
using Electron.Eject;
using Games.Core.Services;
using Games.Modules.Feedback;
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

    public class GameAudio : AudioService, ILevelMusic
    {
        [SerializeField] private AudioClip lvMusicClip;
        [SerializeField] private AudioClip lvHardMusicClip;

        public override void Register(IScope scope)
        {
            base.Register(scope);
            scope.Register<ILevelMusic>(this);
        }

        public override void Unregister(IScope scope)
        {
            base.Unregister(scope);
            scope.Unregister<ILevelMusic>();
        }

        public void PlayLvMusic(LevelType levelType)
        {
            Play(levelType == LevelType.Normal ? lvMusicClip : lvHardMusicClip);
        }
    }
}
