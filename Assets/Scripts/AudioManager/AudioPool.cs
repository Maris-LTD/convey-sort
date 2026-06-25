using UnityEngine;
using UnityEngine.Audio;

namespace MNV
{
    public class AudioPool
    {
        private readonly AudioSource[] sources;

        public AudioPool(
            Transform parent,
            int size,
            AudioMixerGroup mixerGroup)
        {
            sources = new AudioSource[size];

            for (int i = 0; i < size; i++)
            {
                var go = new GameObject($"Audio_{i}");

                go.transform.SetParent(parent);

                var source = go.AddComponent<AudioSource>();

                source.playOnAwake = false;
                source.outputAudioMixerGroup = mixerGroup;

                sources[i] = source;
            }
        }

        public AudioSource GetAvailable()
        {
            foreach (var source in sources)
            {
                if (!source.isPlaying)
                    return source;
            }

            return null;
        }
    }
}