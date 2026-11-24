using Electron.Eject;
using UnityEngine;

namespace Electron.Eject.Samples.KeyedUsage
{
    // Consumer keyed binding: pull AudioClip theo key.
    // [Inject] field với keyed:
    //     [Inject(key: "music")] private readonly AudioClip _bgm;
    // Weaver rewrite mỗi access:
    //     EjectService<string, AudioClip>.Get("music")
    public class AudioPlayer : MonoBehaviour
    {
        [SerializeField] private string m_clipKey = "music";

        // Dùng API trực tiếp khi key động (không thể inline literal trong attribute)
        private void Start()
        {
            var clip = Eject.GetService<string, AudioClip>(m_clipKey);
            if (clip == null)
            {
                Debug.LogWarning($"AudioPlayer: clip key '{m_clipKey}' not registered.");
                return;
            }
            var src = GetComponent<AudioSource>();
            if (src == null) src = gameObject.AddComponent<AudioSource>();
            src.PlayOneShot(clip);
        }
    }

    // Variant với [Inject] literal key — weaver inline.
    public class MusicPlayer : MonoBehaviour
    {
        [Inject(key: "music")] private readonly AudioClip _bgm;

        private void Start()
        {
            if (_bgm == null) return;
            GetComponent<AudioSource>()?.PlayOneShot(_bgm);
        }
    }
}