using System.Collections;
using UnityEngine;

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
            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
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
                AudioManager.Instance.PlaySfx(SfxId.CoinCollect);

                yield return new WaitForSeconds(0.02f);
            }
        }
    }
}