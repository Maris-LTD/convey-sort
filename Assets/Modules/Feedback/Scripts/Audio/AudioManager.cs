using Games.Core.Singletons;
using UnityEngine;

namespace Games.Modules.Feedback
{
    public class AudioManager : SingletonDontDestroy<AudioManager>
    {

        [SerializeField]
        private SfxManager sfx;

        [SerializeField]
        private MusicManager music;

        public AudioSettings audioSettings;

        public void PlaySfx(
            int id,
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