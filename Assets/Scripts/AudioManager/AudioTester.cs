using System.Collections;
using UnityEngine;
using Games.Modules.Feedback;

namespace MNV
{
    public class AudioTester : MonoBehaviour
    {
        [SerializeField] private AudioClip musicClip;

        [ContextMenu("Play Music")]
        private void TestMusic()
        {
            AudioManager.Instance.PlayMusic(musicClip);
        }

        [ContextMenu("Play Button")]
        private void TestButton()
        {
            AudioManager.Instance.PlaySfx((int)SfxId.ButtonClick);
        }

        [ContextMenu("Spam Coin")]
        private void TestCoin()
        {
            StartCoroutine(TestCoinRoutine());
        }

        private IEnumerator TestCoinRoutine()
        {
            for (int i = 0; i < 20; i++)
            {
                AudioManager.Instance.PlaySfx((int)SfxId.CoinCollect);

                yield return new WaitForSeconds(0.02f);
            }
        }
    }
}