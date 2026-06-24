using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MNV
{
    [CreateAssetMenu]
    public class SfxDatabase : ScriptableObject
    {
        [SerializeField]
        private List<SfxEntry> entries;

        private Dictionary<SfxId, AudioClip> cache;

        private void Build()
        {
            if (cache != null)
                return;

            cache = entries.ToDictionary(
                x => x.id,
                x => x.clip);
        }

        public AudioClip Get(SfxId id)
        {
            Build();
            return cache[id];
        }
    }
}