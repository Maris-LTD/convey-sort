using DG.Tweening;
using UnityEngine;

namespace MNV
{
    public class MusicManager : MonoBehaviour
    {
        [SerializeField] private AudioSource sourceA;

        [SerializeField] private AudioSource sourceB;

        private bool usingA = true;

        public void Play(
            AudioClip clip,
            float fade = 0.5f)
        {
            AudioSource current =
                usingA ? sourceA : sourceB;

            AudioSource next =
                usingA ? sourceB : sourceA;

            next.clip = clip;
            next.volume = 0;

            next.Play();

            next.DOFade(1f, fade);

            current.DOFade(0f, fade)
                .OnComplete(() => { current.Stop(); });

            next.loop = current.loop = true;

            usingA = !usingA;
        }

        public void StopMusic()
        {
            AudioSource current = usingA ? sourceA : sourceB;

            current.DOFade(0f, 1f)
                .OnComplete(() => { current.Stop(); }
                );
        }
    }
}