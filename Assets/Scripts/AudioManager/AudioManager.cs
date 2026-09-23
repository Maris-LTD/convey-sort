using Games.Core.Singletons;
using MNV;
using UnityEngine;

namespace MNV
{
    public class AudioManager : SingletonDontDestroy<AudioManager>
    {

        [SerializeField]
        private SfxManager sfx;

        [SerializeField]
        private MusicManager music;

        public AudioSettings audioSettings;

        public void PlaySfx(
            SfxId id,
            float volume = 1f)
        {
            sfx.Play(
                id,
                volume);
        }

        public void PlayMusic(
            AudioClip clip)
        {
            music.Play(clip);
        }

        public void StopMusic()
        {
            music.StopMusic();
        }
    }
}