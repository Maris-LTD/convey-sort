using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    [Serializable]
    public class FeatureEntry
    {
        public int unlockAtLevel;
        public Sprite icon;
        public string featureName;
        [TextArea] public string description;
    }

    [CreateAssetMenu(fileName = nameof(FeatureDatabase), menuName = "VcGame/Shared/" + nameof(FeatureDatabase), order = 0)]
    public class FeatureDatabase : ScriptableObject
    {
        [SerializeField] private List<FeatureEntry> features = new();

        public IReadOnlyList<FeatureEntry> Features => features;
    }
}
