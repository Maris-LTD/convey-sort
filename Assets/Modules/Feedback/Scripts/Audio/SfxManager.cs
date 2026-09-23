using UnityEngine;
using UnityEngine.Audio;

namespace Games.Modules.Feedback
{
    public class SfxManager : MonoBehaviour
    {
        [SerializeField]
        private SfxDatabase database;

        [SerializeField]
        private AudioMixerGroup mixerGroup;

        [SerializeField]
        private int poolSize = 20;

        private AudioPool pool;
        private SfxRateLimiter limiter;

        private void Awake()
        {
            pool = new AudioPool(
                transform,
                poolSize,
                mixerGroup);

            limiter = new SfxRateLimiter();

            limiter.Register(
                FeedbackSfx.CoinCollect,
                0.001f);
        }

        public void Play(
            int id,
            float volume = 1f)
        {
            if (!limiter.CanPlay(id))
                return;

            AudioClip clip = database.Get(id);

            AudioSource source =
                pool.GetAvailable();

            if (source == null)
                return;

            source.PlayOneShot(
                clip,
                volume);
        }
    }
}