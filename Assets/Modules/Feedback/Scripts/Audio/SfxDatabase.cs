using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Games.Modules.Feedback
{
    [CreateAssetMenu]
    public class SfxDatabase : ScriptableObject
    {
        [SerializeField]
        private List<SfxEntry> entries;

        private Dictionary<int, AudioClip> cache;

        private void Build()
        {
            if (cache != null)
                return;

            cache = entries.ToDictionary(
                x => x.id,
                x => x.clip);
        }

        public AudioClip Get(int id)
        {
            Build();
            return cache[id];
        }
    }
}