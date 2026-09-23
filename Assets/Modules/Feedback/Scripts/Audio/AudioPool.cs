using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Games.Modules.Feedback
{
    public class AudioPool
    {
        // Chặn runaway. Coin cần ~18 voice cùng lúc (clip 0.893s / arrival mỗi 0.05s),
        // phần còn lại là headroom cho sfx khác chạy chồng.
        private const int HardCap = 32;

        private readonly List<AudioSource> sources;
        private readonly Transform parent;
        private readonly AudioMixerGroup mixerGroup;

        public AudioPool(
            Transform parent,
            int size,
            AudioMixerGroup mixerGroup)
        {
            this.parent = parent;
            this.mixerGroup = mixerGroup;

            sources = new List<AudioSource>(size);

            for (int i = 0; i < size; i++)
                Create();
        }

        /// <summary>
        /// Source rảnh đầu tiên; hết thì tạo thêm (tới HardCap). Trước đây trả null khi
        /// hết, mà SfxManager.Play() gặp null là return luôn → tiếng bị bỏ im lặng, nghe
        /// như âm thanh đứt một nhịp giữa chuỗi coin rồi mới chạy tiếp.
        /// </summary>
        public AudioSource GetAvailable()
        {
            for (int i = 0; i < sources.Count; i++)
            {
                if (!sources[i].isPlaying)
                    return sources[i];
            }

            return sources.Count < HardCap ? Create() : null;
        }

        private AudioSource Create()
        {
            var go = new GameObject($"Audio_{sources.Count}");

            go.transform.SetParent(parent);

            var source = go.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.outputAudioMixerGroup = mixerGroup;

            sources.Add(source);

            return source;
        }
    }
}