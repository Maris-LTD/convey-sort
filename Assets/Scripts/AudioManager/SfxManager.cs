using UnityEngine;
using UnityEngine.Audio;

namespace MNV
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
                SfxId.CoinCollect,
                0.05f);

            limiter.Register(
                SfxId.Match,
                0.03f);
        }

        public void Play(
            SfxId id,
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